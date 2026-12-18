using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace Colares.EditorTools {
public sealed class UpdateCenter : EditorWindow {
 sealed class Entry {public string path;public int major,minor,patch;public string title,version;}
 List<Entry> entries=new List<Entry>();string search="";Vector2 scroll;bool latest=true;
 [MenuItem("Colares/00 - Central de Atualizacoes",false,-100)]
 static void Open(){GetWindow<UpdateCenter>("Colares Updates");}
 void OnEnable(){Refresh();EditorApplication.projectChanged+=Refresh;}
 void OnDisable(){EditorApplication.projectChanged-=Refresh;}
 void OnFocus(){Refresh();}
 void Refresh(){entries.Clear();foreach(var method in TypeCache.GetMethodsWithAttribute<MenuItem>()){foreach(MenuItem item in method.GetCustomAttributes(typeof(MenuItem),false)){if(item.validate||!item.menuItem.StartsWith("Colares/RC"))continue;var match=Regex.Match(item.menuItem,@"^Colares/RC(\d+)(?:\.(\d+))?(?:\.(\d+))?\s*-\s*(.*)$");if(!match.Success)continue;int.TryParse(match.Groups[1].Value,out int major);int.TryParse(match.Groups[2].Value,out int minor);int.TryParse(match.Groups[3].Value,out int patch);entries.Add(new Entry{path=item.menuItem,major=major,minor=minor,patch=patch,version="RC"+match.Groups[1].Value+(match.Groups[2].Success?"."+match.Groups[2].Value:"")+(match.Groups[3].Success?"."+match.Groups[3].Value:""),title=match.Groups[4].Value});}}entries=entries.GroupBy(e=>e.path).Select(g=>g.First()).OrderByDescending(e=>e.major).ThenByDescending(e=>e.minor).ThenByDescending(e=>e.patch).ThenBy(e=>e.title).ToList();Repaint();}
 void OnGUI(){GUILayout.Space(8);GUILayout.Label("COLARES - 1977",EditorStyles.boldLabel);GUILayout.Label("Central de atualizacoes",EditorStyles.largeLabel);EditorGUILayout.HelpBox("Abra a cena mais recente antes de instalar. Cada instalador mantém seu comportamento original.",MessageType.Info);EditorGUILayout.BeginHorizontal();search=EditorGUILayout.TextField("Pesquisar",search);if(GUILayout.Button("Atualizar lista",GUILayout.Width(110)))Refresh();EditorGUILayout.EndHorizontal();latest=EditorGUILayout.ToggleLeft("Mostrar somente as 15 versoes mais recentes",latest);var list=entries.Where(e=>string.IsNullOrWhiteSpace(search)||e.path.IndexOf(search,StringComparison.OrdinalIgnoreCase)>=0).ToList();if(latest&&string.IsNullOrWhiteSpace(search)){var keys=list.Select(e=>(e.major,e.minor,e.patch)).Distinct().Take(15).ToList();list=list.Where(e=>keys.Contains((e.major,e.minor,e.patch))).ToList();}GUILayout.Label(list.Count+" comandos encontrados",EditorStyles.miniLabel);scroll=EditorGUILayout.BeginScrollView(scroll);foreach(var e in list){EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);EditorGUILayout.BeginVertical();GUILayout.Label(e.version,EditorStyles.boldLabel);EditorGUILayout.LabelField(e.title,EditorStyles.wordWrappedLabel);EditorGUILayout.EndVertical();using(new EditorGUI.DisabledScope(EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode)){if(GUILayout.Button("Executar",GUILayout.Width(85),GUILayout.Height(32))){string command=e.path;if(EditorUtility.DisplayDialog("Colares", "Executar "+command+"?", "Executar","Cancelar"))EditorApplication.delayCall+=()=>{if(!EditorApplication.ExecuteMenuItem(command))Debug.LogWarning("Comando indisponivel: "+command);};}}EditorGUILayout.EndHorizontal();}EditorGUILayout.EndScrollView();}
}
}