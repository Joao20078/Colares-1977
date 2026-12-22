using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace Colares.EditorTools {
 public static class Atlas162 {
  const string Root="Assets/Resources/Colares/Languages/";
  const string Input="Localization/Colares.tsv";
  static T Asset<T>(string name) where T:ScriptableObject {
   string path=Root+name+".asset";
   var obj=AssetDatabase.LoadAssetAtPath<T>(path);
   if(obj)return obj;
   obj=ScriptableObject.CreateInstance<T>();
   AssetDatabase.CreateAsset(obj,path);return obj;
  }
  [MenuItem("Colares/Idiomas/Importar Colares.tsv")]
  public static void Import(){
   var rows=File.ReadAllLines(Input).Select(l=>l.Split('\t')).ToArray();
   if(!rows[0].Skip(1).SequenceEqual(Lex.Codes)||rows.Skip(1).Any(r=>r.Length!=11||r.Any(string.IsNullOrWhiteSpace))
     ||rows.Select(r=>r[0]).Distinct().Count()!=rows.Length)throw new InvalidDataException(Input);
   if(!AssetDatabase.IsValidFolder(Root.TrimEnd('/')))AssetDatabase.CreateFolder("Assets/Resources/Colares","Languages");
   var shared=Asset<SharedTableData>("Colares");
   shared.TableCollectionName="Colares";
   long id=shared.Entries.Count==0?0:shared.Entries.Max(e=>e.Id);
   foreach(var row in rows.Skip(1))if(shared.GetEntry(row[0])==null)shared.AddKey(row[0],++id);
   EditorUtility.SetDirty(shared);
   for(int i=0;i<Lex.Codes.Length;i++){
    var table=Asset<StringTable>(Lex.Codes[i]);
    table.SharedData=shared;
    table.LocaleIdentifier=new LocaleIdentifier(Lex.Codes[i]);
    foreach(var row in rows.Skip(1))table.AddEntry(shared.GetId(row[0]),row[i+1].Replace("\\n","\n").Replace("\\s"," "));
    EditorUtility.SetDirty(table);
   }
   AssetDatabase.SaveAssets();
   Check();
  }
  public static void Check(){
   var lines=File.ReadAllLines(Input);
   foreach(string code in Lex.Codes){
    var t=Resources.Load<StringTable>("Colares/Languages/"+code);
    int column=Array.IndexOf(Lex.Codes,code)+1;
    if(!t||t.LocaleIdentifier.Code!=code||t.Count!=lines.Length-1)throw new InvalidDataException(code);
    foreach(string line in lines.Skip(1)){
     var row=line.Split('\t');
     if(t.GetEntry(row[0])?.LocalizedValue!=row[column].Replace("\\n","\n").Replace("\\s"," "))throw new InvalidDataException(code+" "+row[0]);
    }
    Debug.Log($"RC162 tabela {code} = {t.Count}");
   }
  }
 }
}
