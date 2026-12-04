package com.resekai.customprofile;

import android.app.Activity;
import android.app.Fragment;
import android.content.ContentResolver;
import android.content.ContentValues;
import android.content.Context;
import android.content.Intent;
import android.database.Cursor;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.provider.MediaStore;
import android.provider.OpenableColumns;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;

/**
 * SekaiCP's files on Android, where an app cannot open a folder for the user: exports and card pictures are copied
 * into the shared Download and Pictures folders (MediaStore, Android 10+), imports come in through the system picker.
 */
public final class CPAndroidFiles {
    /** The picker's answer: null while it is open, "" when cancelled, the copied file's path, or "!" + an error. */
    private static String picked;

    private CPAndroidFiles() {
    }

    /**
     * Copies a file into a shared folder such as "Download/SekaiCP" or "Pictures/SekaiCP" (images go to the gallery);
     * returns that folder + the name, or null before Android 10, where it needs a storage permission.
     */
    public static String publish(Context context, String path, String folder, String mime) throws IOException {
        if (Build.VERSION.SDK_INT < 29) return null;
        File source = new File(path);
        ContentValues values = new ContentValues();
        values.put(MediaStore.MediaColumns.DISPLAY_NAME, source.getName());
        values.put(MediaStore.MediaColumns.MIME_TYPE, mime);
        values.put(MediaStore.MediaColumns.RELATIVE_PATH, folder);
        values.put(MediaStore.MediaColumns.IS_PENDING, 1);
        ContentResolver resolver = context.getContentResolver();
        Uri collection = mime.startsWith("image/") ? MediaStore.Images.Media.EXTERNAL_CONTENT_URI : MediaStore.Downloads.EXTERNAL_CONTENT_URI;
        Uri uri = resolver.insert(collection, values);
        if (uri == null) throw new IOException("MediaStore insert failed");
        try (InputStream in = new FileInputStream(source); OutputStream out = resolver.openOutputStream(uri)) {
            if (out == null) throw new IOException("MediaStore open failed");
            copy(in, out);
        } catch (IOException e) {
            resolver.delete(uri, null, null);
            throw e;
        }
        values.clear();
        values.put(MediaStore.MediaColumns.IS_PENDING, 0);
        resolver.update(uri, values, null, null);
        return folder + "/" + source.getName();
    }

    /** Opens the system file picker; the chosen file is copied into folder. Poll takePicked() for the answer. */
    public static void pick(final Activity activity, final String folder) {
        setPicked(null);
        activity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                PickFragment fragment = new PickFragment();
                Bundle args = new Bundle();
                args.putString("folder", folder);
                fragment.setArguments(args);
                activity.getFragmentManager().beginTransaction().add(fragment, "sekaicp-pick").commitAllowingStateLoss();
            }
        });
    }

    /** The picker's answer once (see picked); null while there is none. */
    public static synchronized String takePicked() {
        String answer = picked;
        picked = null;
        return answer;
    }

    private static synchronized void setPicked(String answer) {
        picked = answer;
    }

    /** Asks for the file and receives the answer; Unity's activity has no result hook of its own. */
    public static final class PickFragment extends Fragment {
        private static final int REQUEST = 0x5ec;

        @Override
        public void onCreate(Bundle state) {
            super.onCreate(state);
            if (state != null) return; // recreated with the activity: the picker was already asked
            Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT);
            intent.addCategory(Intent.CATEGORY_OPENABLE);
            intent.setType("*/*");
            try {
                startActivityForResult(intent, REQUEST);
            } catch (Exception e) {
                finish("!" + e.getMessage());
            }
        }

        @Override
        public void onActivityResult(int request, int result, Intent data) {
            if (request != REQUEST) return;
            if (result != Activity.RESULT_OK || data == null || data.getData() == null) {
                finish("");
                return;
            }
            try {
                finish(copyIn(getActivity(), data.getData(), getArguments().getString("folder")));
            } catch (Exception e) {
                finish("!" + e.getMessage());
            }
        }

        private void finish(String answer) {
            setPicked(answer);
            getFragmentManager().beginTransaction().remove(this).commitAllowingStateLoss();
        }
    }

    private static String copyIn(Context context, Uri uri, String folder) throws IOException {
        File target = new File(folder, displayName(context, uri));
        target.getParentFile().mkdirs();
        try (InputStream in = context.getContentResolver().openInputStream(uri); OutputStream out = new FileOutputStream(target)) {
            if (in == null) throw new IOException("cannot read " + uri);
            copy(in, out);
        }
        return target.getAbsolutePath();
    }

    private static String displayName(Context context, Uri uri) {
        String name = null;
        try (Cursor cursor = context.getContentResolver().query(uri, new String[] { OpenableColumns.DISPLAY_NAME }, null, null, null)) {
            if (cursor != null && cursor.moveToFirst()) name = cursor.getString(0);
        } catch (Exception ignored) {
            // some providers answer no query; the fallback name below does
        }
        if (name != null) name = name.replace('/', '_').replace('\\', '_');
        if (name == null || name.isEmpty() || name.equals(".") || name.equals("..")) name = "import_" + System.currentTimeMillis();
        return name;
    }

    private static void copy(InputStream in, OutputStream out) throws IOException {
        byte[] buffer = new byte[64 * 1024];
        int n;
        while ((n = in.read(buffer)) > 0) out.write(buffer, 0, n);
    }
}
