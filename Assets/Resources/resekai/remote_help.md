# SekaiCP 名片编辑器 · 远程控制说明

你正在通过 HTTP 控制用户电脑上一台正在运行的「SekaiCP」（《世界计划》自定义名片编辑器，版本 {{VERSION}}）。
你可以：读写名片数据（JSON）、在编辑器里增删改元素、像人一样点按和拖动界面、截图、把名片渲染成图片、查素材编号。
这些接口只能操作这个程序，不能执行命令，也不能读写它自己文件夹以外的文件。

## 1. 怎么调用

- 地址：`{{BASE}}`
- 令牌：`{{TOKEN}}`。放在请求头 `Authorization: Bearer {{TOKEN}}` 里，或者加在地址后面 `?token={{TOKEN}}`，两种方式都可以。
- 调用工具：`POST {{BASE}}/api/<工具名>`，请求体是参数组成的 JSON 对象；没有参数可以不带请求体。
- 只能发 GET 的环境：`GET {{BASE}}/api/<工具名>?token={{TOKEN}}&参数=值`。值按 JSON 解析：数字、`true`/`false`、`[1,2,3]` 这样的数组都可以，解析不了的当作字符串；数组和对象需要 URL 编码。
- 成功时返回：`{"ok":true,"tool":"…","result":{…},"message":"…","image":"…"}`
  - `result`：结构化结果。`message`：给人看的说明。
  - `image`：截图和渲染会返回图片地址，里面已经带了令牌，直接 GET 就能拿到 JPG/PNG。
- 失败时返回：`{"ok":false,"error":"…"}`，error 会写明原因和下一步怎么做。HTTP 状态码：400 参数不对，401 令牌不对，404 没有这个工具/名片/图片，409 当前状态不允许（比如编辑器没打开），504 超时。
- 程序一次只执行一个工具，单次最长 120 秒。客户端超时请设到 180 秒以上。
- 批量调用：`POST {{BASE}}/api/batch`，请求体 `{"calls":[{"tool":"…","args":{…}}, …],"stop_on_error":true}`，最多 200 个，按顺序执行。网络慢时尽量用它。
- 每个工具参数的 JSON Schema：`GET {{BASE}}/tools`（不需要令牌）。本说明：`GET {{BASE}}/help`。

curl 例子：
```
curl -s -X POST {{BASE}}/api/status -H "Authorization: Bearer {{TOKEN}}"
curl -s -X POST {{BASE}}/api/editor -H "Authorization: Bearer {{TOKEN}}" -H "Content-Type: application/json" -d '{"action":"elements"}'
curl -s "{{BASE}}/api/screenshot?token={{TOKEN}}&ui=true"
```

Python 例子：
```python
import json, urllib.request, urllib.error
BASE, TOKEN = "{{BASE}}", "{{TOKEN}}"
def call(tool, **args):
    req = urllib.request.Request(f"{BASE}/api/{tool}", data=json.dumps(args).encode(),
                                 headers={"Authorization": "Bearer " + TOKEN, "Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(req, timeout=180) as r:
            return json.load(r)
    except urllib.error.HTTPError as e:
        return json.load(e)          # {"ok": false, "error": "..."}
print(call("status"))
```

## 2. 两种坐标

- **画面坐标**（ui、screenshot、elements 的 rect）：一张 `width` 像素宽的截图上的像素，左上角为原点，x 向右、y 向下。`width` 默认 960，高度按窗口比例算。点按用的 x、y 和截图上看到的位置一致；换了 width，就要用同一个 width 的坐标。
- **名片坐标**（名片 JSON、editor 的 position/scale/rotation）：名片自己的单位，原点在名片中心，x 向右、**y 向上**。名片的宽高见 status 或 elements 的 `card_size`。
  - `rotation`：度，正数顺时针（和画面上看到的一致）。
  - `scale`：一个数，或 `[x,y]`；x 为负数表示左右翻转。在编辑器里改时和手动缩放一样有上下限（最大 2 倍）。

## 3. 画面和流程

程序有两个场景：开始面板（`title`，用户在这里选账号、导入导出、改设置）和游戏的名片界面。名片界面里有：
- `cards`：名片列表。上方是 10 个名片组的标签（profile_id 1–10），下面是这一组的名片（card_id）。
- `editor`：名片编辑器。打开时只能编辑这一张，保存（save）后才写进存档并更新缩略图。
- `viewer`、`template`：查看名片、选模板。

`status` 的 `screen` 告诉你现在在哪。推荐流程：
1. `status` → 不在名片界面就 `navigate {"to":"cards"}`。
2. `cards {"action":"list"}` 看有哪些名片。
3. 改已有的：`navigate {"to":"editor","profile_id":1,"card_id":2}`；新建：`navigate {"to":"new_card","profile_id":1,"template":0}`。
4. `editor {"action":"elements"}` 看元素，`screenshot {"region":"card"}` 或 `render` 看效果。
5. 用 `editor add/update/delete/layer…` 改，或者用 `ui` 像人一样拖、捏、点按钮。每步都可以 `editor undo`。
6. `editor {"action":"save"}` 保存，`editor {"action":"close"}` 回到列表。

整张名片的数据也可以直接读写：`cards get/put`（不经过编辑器，不重画缩略图），或在编辑器里 `editor get_json/set_json`（可撤销，save 时重画缩略图）。

## 4. 名片 JSON

一张名片是若干个元素列表：
`generals`（玩家信息部件）、`generalBackgrounds`（通用背景）、`storyBackgrounds`（剧情背景）、`standMembers`（立绘）、`cardMembers`（卡面）、`honors`（称号）、`bondsHonors`（羁绊称号）、`texts`（文字）、`collections`（收藏品）、`others`（其他图片）、`shapes`（形状）、`stamps`（贴纸）、`characterIcons`（角色头像）、`materials`（素材）、`userInterfaceIcons`（图标）。

每个元素都有 `objectData`：`position {x,y,z}`、`scale {x,y,z}`、`rotation {x,y,z,w}`（四元数）、`layer`（层级，0 最底）、`lock`、`visible`。其余字段按类：
- 图片类（背景、立绘、贴纸、头像、素材、其他）：`id`（catalog 里的编号）。
- `texts`：`text`、`fontId`（catalog fonts）、`colorId`、`outlineColorId`（catalog colors）、`size`（字号，新建默认 24）、`outlineSize`、`lineSpacing`、`type`（对齐，513 = 居中）。游戏字体是日文字体，简体中文特有的字（如「这」「过」）显示不出来。
- `shapes`：`id`、`colorId`、`outlineColorId`、`alpha`、`outlineAlpha`、`outlineSize`。`userInterfaceIcons`：`id`、`colorId`、`alpha`。
- `cardMembers`：`id`（卡面编号）、`type`（2 整张，默认；1 裁切）、`showMasterRank`、`useAfterSpecialTraining`（取 catalog cardMembers 里这张卡给的 `afterSpecialTraining`；只有特训后立绘的卡总是 true）。
- `honors`：`id`、`rarity`、`fullSize`、`honorBackgroundId`、`honorWordId`；`bondsHonors`：`id`、`wordId`（catalog bondsHonors 每条的 `words` 里选）、`fullSize`、`inverse`、`useUnitVirtualSinger`（只对 `unitVirtualSinger` 为 true 的有效）。
- `generals`：`type`（玩家信息部件的种类，即 catalog generals 的 id，如名字、总合力、卡组）。

写了不属于这一类的字段会报错并列出可用字段。

最可靠的做法：先 `editor get_json` 或 `cards get` 看一张现成名片，照着它的格式写。

## 5. 工具

### status `{}`
`screen`、`dialogs`（打开的对话框）、`ready`、`downloading`（正在下载的素材数）。打开编辑器时有 `editor`：`profile_id`、`card_id`、`elements`、`max_elements`、`selected`（选中的元素编号，0 为没有）、`can_undo`、`can_redo`、`unsaved`、`card_size`。

### screenshot `{width?=960, region?="screen"|"card", ui?=false}`
截取窗口里的画面（JPG），和用户看到的一样。`region=card` 只截编辑器里的名片（含选中框）。`ui=true` 时同时返回能点的元素列表（同 `ui list`）。

### ui `{action, …}`
像人一样操作。触摸走游戏本身的输入，按钮、列表、编辑器里拖动/缩放元素都和真手指一样。
- `list {filter?, width?}`：现在能点到的元素：`id`、`kind`（button、toggle、input、scroll、slider、touch…）、`text`、`name`、`rect [x,y,w,h]`。被挡住的不会列出。
- `tap`、`double_tap`、`long_press {duration?=1}`：用 `target`（list 的 id，或界面上的文字）或 `x`、`y`。
- `drag {to:[x,y] 或 dx,dy, duration?=0.3, hold?=0}`：拖动。滚动列表、拖动编辑器里的元素都用它。
- `pinch {x,y 或 target, scale?=1, angle?=0, radius?=80, duration?=0.4}`：双指缩放和旋转（在编辑器里作用于选中的元素）。`angle` 正数顺时针。
- `scroll {x,y 或 target, amount?=-3}`：鼠标滚轮，正数向上。
- `type {text, target?, submit?=true}`：给输入框填字（整段替换）。给了 target 会先点它。
- `back`：点左上角的返回（在名片列表上会回到开始面板）。
- 每个动作后等 `wait`（默认 0.5 秒）再返回当前 `screen` 和 `dialogs`；加 `shot:true` 顺便截图。
- 列表的 id 只对应最近一次 `list`，画面变了就重新 list。开始面板（title）不是游戏界面，不能点，用 navigate 和 account。

### navigate `{to, profile_id?, card_id?, template?=0, card?, discard?=false}`
- `title`：回开始面板。`cards`：名片列表（给 profile_id 就切到那一组）。
- `editor`：打开 `profile_id` 组的 `card_id`。`new_card`：在 `profile_id` 组新建，`template` 0 为空白、1、2… 是游戏自带模板，或给 `card`（名片 JSON）起头。
- 会等画面加载完再返回（素材要下载时可能要几十秒；超时就再调用一次或看 status）。
- 编辑器里有未保存的修改时，离开会被拒绝：先 `editor save`，或加 `discard:true`。

### cards `{action, …}`（存档里的名片，不经过编辑器）
- `list`：各名片组的名字和名片（`card_id`、`seq` 顺序、`elements` 元素数），`active_profile` 是正在展示的组。
- `get {profile_id, card_id}`：名片 JSON。
- `put {profile_id, card, card_id?}`：写入（不给 card_id 就新建）。不会重画缩略图：要更新列表里的缩略图，就在编辑器里打开它再 save。
- `delete`、`copy {to_profile_id?}`、`reorder {profile_id, order:[card_id…]}`、`rename_profile {profile_id, name}`、`set_profile {profile_id}`（0 = 不用自定义名片）。
- 编辑器打开时只能 list 和 get。

### editor `{action, …}`（在打开的编辑器里，和手动编辑一样可撤销）
- `elements {width?}`：元素从最底层到最上层，`index` 从 1 开始；每个有 `list`、`type`、`fields`（该类字段）、`position`、`scale`、`rotation`、`visible`、`lock`、`selected`、`rect`（画面坐标，可以拿去 ui drag/tap）。还有 `card_size` 和 `card_rect`。
- `add {element}`：`element` = `{"list":"stamps","id":12,"position":[0,0],"scale":1,"rotation":0}`，文字如 `{"list":"texts","text":"你好","size":40,"colorId":1,"position":[0,-200]}`。没给的字段用游戏新建时的默认值，不给 scale 时太大的元素会自动缩到名片里。新元素在最上层并被选中。
- `update {index, changes}`：`changes` 里的 `position`、`scale`、`rotation`、`visible`、`lock` 直接改；其它字段（如 `text`、`colorId`、`id`）会按新数据重建这个元素，层级不变（撤销要按几次）。
- `delete {index}`、`duplicate {index}`、`layer {index, to: front|back|up|down|编号}`、`select {index}`、`deselect`。
- `undo`、`redo`、`revert`（撤销全部未保存的修改）。
- `get_json`：编辑器里现在的整张名片。`set_json {card}`：用整张 JSON 替换全部元素（一次删除 + 逐个添加）。
- `save`：保存并重画缩略图。`close {save?, discard?}`：回到名片列表。
- 元素上限见 status 的 `max_elements`（用户可在设置里改，或 `account limits`）。

### render `{width?, save?=false}`
用游戏自己的渲染把编辑器里的名片画成 PNG（没有界面、选中框），和保存缩略图、拍照是同一条路。`width` 默认名片原尺寸。`save:true` 同时存到用户的「图片/SekaiCP」。

### catalog `{category?, query?, limit?=100, offset?=0}`
素材编号。不给 category 列出所有类别和数量。类别名同名片 JSON 的列表名，另有 `fonts`、`colors`。`query` 按名称或编号筛选。

### account `{action, …}`
- `export_cards`、`export_account`：导出到用户的「文档/SekaiCP/export」，返回路径。
- `import {file?}`：从「文档/SekaiCP/import」导入（不给 file 就列出文件）；要在开始面板做（先 navigate title）。
- `limits {elements?, text?}`：查看或修改编辑器上限（elements 0 = 主数据的值；text -1 = 原版，0 = 不限）。

## 6. 限制和已知问题

- **窗口要能画出来**：程序最小化或用户的远程桌面断开时，截图可能是空白，status 的 `focused` 和 `longest_frame` 可以参考。
- **素材按需下载**：第一次用到的背景、卡面要下载，navigate、add 会等它；status 的 `downloading` 显示进度。
- **截图保存数量**：只保留最近 64 张。
- **输入框**：`ui type` 整段替换文字，不模拟逐字输入法。

## 7. 工作守则

- 名片是用户的作品。改已有的名片前先 `cards get` 留一份 JSON，或用 `cards copy` 复制一张再改。
- 用户正在看着这个窗口：动作之间不要太快，改完告诉用户改了什么。
- 不要删除用户的名片，除非用户明确要求。

## 8. MCP（可选）

同一套工具也以 MCP（Streamable HTTP）的形式提供：`POST {{BASE}}/mcp`，请求头和上面一样。MCP 里图片直接以图片内容返回，其余行为相同。
