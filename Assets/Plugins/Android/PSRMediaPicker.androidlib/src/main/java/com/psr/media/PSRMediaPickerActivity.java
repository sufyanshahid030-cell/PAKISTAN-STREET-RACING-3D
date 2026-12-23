package com.psr.media;

import android.app.Activity;
import android.content.Intent;
import android.net.Uri;
import android.provider.OpenableColumns;
import android.webkit.MimeTypeMap;
import android.os.Bundle;
import com.unity3d.player.UnityPlayer;
import java.io.File;
import java.io.FileOutputStream;
import java.io.InputStream;

public final class PSRMediaPickerActivity extends Activity {
    private static final int REQUEST_MEDIA = 7301;
    private static String targetObject;
    private static String callbackMethod;
    private static String mediaKind;

    public static void launch(Activity activity, String objectName, String callback, String mimeType) {
        targetObject = objectName;
        callbackMethod = callback;
        mediaKind = mimeType != null && mimeType.startsWith("video/") ? "video" : "audio";
        Intent intent = new Intent(activity, PSRMediaPickerActivity.class);
        intent.addFlags(Intent.FLAG_ACTIVITY_NO_ANIMATION);
        activity.startActivity(intent);
    }

    @Override protected void onCreate(Bundle state) {
        super.onCreate(state);
        Intent pick = new Intent(Intent.ACTION_OPEN_DOCUMENT);
        pick.addCategory(Intent.CATEGORY_OPENABLE);
        pick.setType(mediaKind.equals("video") ? "video/*" : "audio/*");
        pick.putExtra(Intent.EXTRA_ALLOW_MULTIPLE, mediaKind.equals("audio"));
        pick.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION | Intent.FLAG_GRANT_PERSISTABLE_URI_PERMISSION);
        startActivityForResult(pick, REQUEST_MEDIA);
    }

    private String queryDisplayName(Uri uri) {
        try (android.database.Cursor cursor = getContentResolver().query(uri,
                new String[] { OpenableColumns.DISPLAY_NAME }, null, null, null)) {
            if (cursor != null && cursor.moveToFirst()) return cursor.getString(0);
        } catch (Exception ignored) { }
        return null;
    }

    private String copySelectedUri(Uri uri) throws Exception {
        try {
            getContentResolver().takePersistableUriPermission(uri, Intent.FLAG_GRANT_READ_URI_PERMISSION);
        } catch (Exception ignored) { }
        String extension = "bin";
        String mime = getContentResolver().getType(uri);
        if (mime != null) {
            String mapped = MimeTypeMap.getSingleton().getExtensionFromMimeType(mime);
            if (mapped != null && mapped.matches("[A-Za-z0-9]{1,8}")) extension = mapped;
        }
        String displayName = queryDisplayName(uri);
        if (displayName != null) {
            int dot = displayName.lastIndexOf('.');
            if (dot >= 0 && dot < displayName.length() - 1) {
                String candidate = displayName.substring(dot + 1);
                if (candidate.matches("[A-Za-z0-9]{1,8}")) extension = candidate;
            }
        }
        String fileName = "psr_" + System.currentTimeMillis() + "_" + Math.abs(uri.hashCode()) + "." + extension;
        File directory = new File(getExternalFilesDir(null), "PSRMedia");
        if (!directory.exists() && !directory.mkdirs()) throw new Exception("media directory unavailable");
        File target = new File(directory, fileName);
        try (InputStream input = getContentResolver().openInputStream(uri);
             FileOutputStream output = new FileOutputStream(target)) {
            if (input == null) throw new Exception("cannot open selected media");
            byte[] buffer = new byte[65536];
            int read;
            while ((read = input.read(buffer)) > 0) output.write(buffer, 0, read);
        }
        return target.getAbsolutePath();
    }

    @Override protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        super.onActivityResult(requestCode, resultCode, data);
        String result = "";
        if (requestCode == REQUEST_MEDIA && resultCode == RESULT_OK && data != null) {
            java.util.ArrayList<String> paths = new java.util.ArrayList<>();
            try {
                if (data.getClipData() != null) {
                    android.content.ClipData clip = data.getClipData();
                    for (int i = 0; i < clip.getItemCount(); i++) {
                        Uri uri = clip.getItemAt(i).getUri();
                        if (uri != null) paths.add(copySelectedUri(uri));
                    }
                } else if (data.getData() != null) {
                    paths.add(copySelectedUri(data.getData()));
                }
                if (!paths.isEmpty()) result = mediaKind + "|" + String.join("\\n", paths);
            } catch (Exception error) {
                result = "";
            }
        }
        if (targetObject != null && callbackMethod != null)
            UnityPlayer.UnitySendMessage(targetObject, callbackMethod, result);
        finish();
    }
}
