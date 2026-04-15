// #if UNITY_EDITOR
// using System;
// using System.Linq;
// using System.Reflection;
// using UnityEditor;
// using UnityEngine;
// using System.Collections.Generic;
// using Newtonsoft.Json;
// using System.IO;
// using UnityEditor.Build;
// using UnityEditor.Build.Reporting;

// namespace Titan.RemoteConfig.Editor
// {
//     public class RemoteConfigPreBuildProcessor : IPreprocessBuildWithReport
//     {
//         public int callbackOrder => 0; // Thứ tự gọi, 0 là mặc định

//         public void OnPreprocessBuild(BuildReport report)
//         {
// #if FIREBASE_REMOTE_CONFIG
//             RemoteConfigEditorScanner.ScanRemoteConfigs();
// #endif
//         }
//     }

//     public static class RemoteConfigEditorScanner
//     {
//         [MenuItem("Titan/RemoteConfigLog")]
//         public static void ScanRemoteConfigs()
//         {
//             string OutputJsonPath = $"Assets/Resources/{RemoteConfigLog.FILE_NAME}.json";

//             // Danh sách các kiểu RemoteConfig cần tìm
//             Dictionary<Type, string> RemoteConfigTypes = new Dictionary<Type, string>
//             {
//                 { typeof(RemoteConfigInt), "NUMBER" },
//                 { typeof(RemoteConfigString), "STRING"},
//                 { typeof(RemoteConfigBool), "BOOLEAN" },
//                 { typeof(RemoteConfigJson), "JSON"},
//             };

//             RemoteConfigLog remoteConfigJson = new RemoteConfigLog();
//             int count = 0;

//             var assemblies = AppDomain.CurrentDomain.GetAssemblies();
//             foreach (var assembly in assemblies)
//             {
//                 Type[] types;
//                 try
//                 {
//                     types = assembly.GetTypes();
//                 }
//                 catch (ReflectionTypeLoadException e)
//                 {
//                     types = e.Types.Where(t => t != null).ToArray();
//                 }

//                 foreach (var type in types)
//                 {
//                     if (!type.IsClass || type.IsAbstract) continue;

//                     var fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly);

//                     foreach (var field in fields)
//                     {
//                         if (!RemoteConfigTypes.ContainsKey(field.FieldType)) continue;

//                         object instance = null;

//                         // Nếu là static thì không cần tạo instance
//                         if (!field.IsStatic)
//                         {
//                             try
//                             {
//                                 instance = Activator.CreateInstance(type);
//                             }
//                             catch
//                             {
//                                 continue; // Bỏ qua nếu không tạo được
//                             }
//                         }

//                         object value = field.GetValue(instance);
//                         if (value == null) continue;

//                         string key = TryGetFieldOrProperty(value, "key");  // viết hoa nếu property tên là Key
//                         string defaultValue = TryGetFieldOrProperty(value, "Value");

//                         count++;
//                         if (!remoteConfigJson.parameters.ContainsKey(key))
//                         {
//                             remoteConfigJson.parameters.Add(key, new RemoteConfigObject(defaultValue, RemoteConfigTypes[field.FieldType]));
//                         }
//                     }
//                 }
//             }

//                 try
//                 {
//                     // Chuyển danh sách thành JSON
//                     string json = JsonConvert.SerializeObject(remoteConfigJson, Formatting.Indented);

//                 // Tạo thư mục cha nếu chưa tồn tại
//                 string directory = Path.GetDirectoryName(OutputJsonPath);
//                 if (!Directory.Exists(directory))
//                 {
//                     Directory.CreateDirectory(directory);
//                     Debug.Log($"Created directory: {directory}");
//                 }

//                 // Ghi vào file
//                 File.WriteAllText(OutputJsonPath, json);

//                     // Làm mới AssetDatabase để Unity nhận diện file
//                     AssetDatabase.Refresh();
//                     // Select file trong Project Window
//                     var jsonAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(OutputJsonPath);
//                     if (jsonAsset != null)
//                     {
//                         Selection.activeObject = jsonAsset;
//                         EditorGUIUtility.PingObject(jsonAsset); // Highlight file
//                     }
//                     else
//                     {
//                         Debug.LogError($"Failed to load JSON asset at {OutputJsonPath} for selection.");
//                     }
//                 }
//                 catch (Exception ex)
//                 {
//                     Debug.LogError($"Failed to save JSON file to {OutputJsonPath}: {ex.Message}");
//                 }
//                 Debug.Log(JsonConvert.SerializeObject(remoteConfigJson, Formatting.Indented));
//         }

//         private static string TryGetFieldOrProperty(object obj, string name)
//         {
//             var type = obj.GetType();

//             var field = type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
//             if (field != null)
//                 return field.GetValue(obj)?.ToString() ?? "null";

//             var prop = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
//             if (prop != null && prop.CanRead)
//                 return prop.GetValue(obj)?.ToString() ?? "null";

//             return "N/A";
//         }
//     }
// }
// #endif