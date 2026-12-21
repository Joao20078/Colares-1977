using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Colares.EditorTools
{
    public static class Reconstruction150
    {
        const string Folder = "Assets/Colares/Art/Comunidade/";
        static Transform Find(string path)
        {
            var obj = GameObject.Find(path);
            if (!obj) throw new InvalidDataException(path);
            return obj.transform;
        }

        static T Keep<T>(T asset, string filename) where T : Object
        {
            string path = Folder + filename;
            var prior = AssetDatabase.LoadAssetAtPath<T>(path);
            if (prior)
            {
                EditorUtility.CopySerialized(asset, prior);
                Object.DestroyImmediate(asset);
                return prior;
            }
            AssetDatabase.CreateAsset(asset,path);
            return asset;
        }

        static Material Paint(string name, Color tint, Texture texture = null)
        {
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.color = tint;
            material.mainTexture = texture;
            material.SetFloat("_Smoothness",.14f);
            material.enableInstancing = true;
            return Keep(material,name+".mat");
        }

        static Texture2D Print(string name, int kind)
        {
            int w = kind == 2 ? 288 : 128, h = kind == 2 ? 180 : 160;
            var paper = new Texture2D(w,h,TextureFormat.RGB24,true);
            paper.filterMode = FilterMode.Point;
            var rng = new System.Random(1977+kind);
            for(int x=0;x<w;x++)
            for(int y=0;y<h;y++)
            {
                float grain = .92f + (float)rng.NextDouble()*.08f;
                Color ink = new Color(.88f,.78f,.58f)*grain;
                if(kind==2 && x>10 && x<w-10 && y>21 && y<h-10)
                {
                    float horizon = 86+Mathf.PerlinNoise(x*.12f,1)*12;
                    float shade = y>horizon ? .44f-(y-92)*.003f : y>79 ? .10f : .29f+Mathf.Sin(y*3+x*.03f)*.04f;
                    float light = Vector2.Distance(new Vector2(x,y),new Vector2(184,111));
                    shade += .5f*Mathf.Exp(-light*.28f);
                    if(y<79 && Mathf.Abs(x-184)<(82-y)*.13f+3)shade+=.12f*(float)rng.NextDouble();
                    ink = new Color(.91f,.94f,.88f)*shade*grain;
                }
                if(kind==1 && x>9 && x<w-9 && y>9 && y<h-9)
                {
                    float bank = x-48-Mathf.Sin(y*.048f)*18;
                    if(bank<0)ink*=.65f;
                    if(Mathf.Abs(bank)<2 || (Mathf.Abs(bank-23)<2 && y%7>2))ink*=.48f;
                    if(x%22==0||y%22==0)ink*=.85f;
                    if(Mathf.Abs(x-83)+Mathf.Abs(y-107)<6)ink=new Color(.61f,.17f,.08f);
                }
                if(kind==0)
                {
                    if(y>19 && y<125 && x>14 && x<110-(y/9*7)%23 &&
                        (y+Mathf.RoundToInt(1.6f*Mathf.Sin(x*.16f)))%9<2 && rng.Next(7)>0)ink*=.4f;
                    if(y>134 && y<140 && x>16 && x<59)ink*=.36f;
                    if(Mathf.Abs(Vector2.Distance(new Vector2(x,y),new Vector2(95,26))-12)<2)
                        ink=new Color(.55f,.20f,.11f);
                }
                paper.SetPixel(x,y,ink);
            }
            paper.Apply();
            return Keep(paper,name+".asset");
        }

        static void Place(Transform item, Transform surface, float offset, Material material, int id)
        {
            if(!surface.gameObject.activeInHierarchy || !surface.GetComponent<Renderer>().enabled)
                throw new InvalidDataException("Móvel inativo: "+surface);
            var bounds=surface.GetComponent<Renderer>().bounds;
            var point=bounds.center+surface.right*offset;
            point.y=bounds.max.y+.011f;
            item.SetPositionAndRotation(point,surface.rotation*Quaternion.Euler(0,(id*7)%19-9,0));
            item.localScale=id==5 ? new Vector3(.39f,.014f,.25f) : new Vector3(.27f,.014f,.345f);
            item.GetComponent<Renderer>().sharedMaterial=material;
            Debug.Log($"Arquivo {id} em {surface.name} {point}");
        }

        public static void Redistribute()
        {
            var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
            if(!AssetDatabase.IsValidFolder(Folder.TrimEnd('/')))AssetDatabase.CreateFolder("Assets/Colares/Art","Comunidade");
            var inv=Object.FindFirstObjectByType<Investigation11>();
            var extra=Object.FindFirstObjectByType<StoryExpansion19>();
            var archive=Object.FindFirstObjectByType<OptionalArchive68>();
            inv.expansion=extra;
            var letter=Paint("Correspondencia",Color.white,Print("Carta",0));
            var map=Paint("Croqui",Color.white,Print("Trilha",1));
            inv.horizonPrint=Print("Horizonte",2);
            var photo=Paint("Fotografia",Color.white,inv.horizonPrint);
            inv.titles=new[]{"Carta de chegada","Anotação do pescador","Registro do rádio","Bilhete da capela","Mapa da floresta","Fotografia do horizonte","Relato do cais","Última anotação"};
            extra.titles=new[]{"Registro do posto","Carta do comércio","Caderno da capela","Bilhete de família","Mapa da trilha leste","Registro da clareira","Carta de uma testemunha","Rascunho do relatório"};
            inv.locations=new[]{
                "Quarto de Miguel • primeira casa à esquerda, na cômoda",
                "Barracão de pesca • bancada dos fundos, ao norte do trapiche",
                "Casa do rádio • na mesa da primeira casa à direita",
                "Capela do norte • junto ao altar",
                "Oficina no quintal • atrás da segunda casa à esquerda",
                "Casa de frente para o rio • na cômoda ao sul da encruzilhada da mata",
                "Trapiche • primeira caixa de pesca, junto às cordas",
                "Casa de Miguel • ao lado do rádio na sala",
                "Posto de atendimento • mesa de registros, a oeste do comércio",
                "Comércio do norte • balcão, ao lado da porta",
                "Capela do norte • mesa lateral",
                "Distrito norte • primeira varanda à esquerda, na mesa de dentro",
                "Distrito norte • casa da última varanda à direita",
                "Depois da ponte do igarapé • mesa da cabana na mata",
                "Distrito norte • segunda casa à direita, na sala",
                "Posto de atendimento • mesa do rádio, do lado de fora"
            };
            inv.descriptions=new[]{
                "Miguel, o quarto da frente ficou para você. Deixe a mala na cômoda. Se quiser ouvir o pessoal antes de a maré virar, procure Bento na beira do rio.",
                "Quando puxei a rede já não se ouvia motor. Havia um ponto claro por cima da água. Deixei o que escrevi na bancada, longe da chuva.",
                "O chiado cobriu o fim da música. Raimundo girou o botão duas vezes. Quando a voz voltou, o relógio da sala já batia a hora.",
                "Quem quiser falar com o jornalista, deixe o nome com o zelador. Ele guarda um caderno na mesa lateral.",
                "A lápis, duas curvas no caminho da mata e uma ponte estreita. A ponta da folha se desfez onde alguém tentou apagar uma seta.",
                "No verso, a palavra ‘poente’. A mancha clara pode ser um reflexo na lente. Preciso conferir de onde foi tirada.",
                "Um homem no trapiche aponta para a outra margem. A mulher que vinha com ele diz que a luz vinha de trás das casas.",
                "Guardo aqui a primeira versão da matéria. Antes de mandar qualquer coisa para Belém, vou passar no posto e ouvir as famílias do norte."
            };
            extra.notes=new[]{
                "Na folha de atendimento há horários e iniciais. As famílias chegaram em dias diferentes. As datas de chegada não datam o que viram.",
                "Faltou luz na hora de fechar a venda. O vizinho veio pedir querosene e disse que o rádio ainda tocava na casa dele.",
                "O zelador desenhou o brilho entre duas árvores. Do banco perto da porta, o rio fica escondido pelo telhado da venda.",
                "Minha mãe ouviu a canoa, eu só ouvi o vento. Escrevi em separado o que cada um lembra.",
                "A trilha sai para o nascente, passa pelo igarapé e dobra para a cabana. Há uma clareira depois da ponte.",
                "Do vão da cabana se vê uma faixa de céu. Alguém marcou um clarão na direção do rio, sem anotar a hora.",
                "Pode publicar o que contei, seu Miguel. Só peço que não ponha meu nome. Ainda preciso voltar por aquele caminho.",
                "Rascunho de Miguel. Conferir os horários com os moradores, omitir os nomes pedidos e deixar em aberto a origem das luzes."
            };
            const string dresser="RC06 Interior/RC83 Period interiors/Wooden dresser/Top";
            const string table="RC06 Interior/Dining table/Top";
            string[] paths={"Casa 0/"+dresser,"Fishing warehouse/Work bench","Casa 1/"+table,
                "Capela secundaria/RC41 Details/Altar","Rear yard Casa 2/Work bench","Casa 6/"+dresser,
                "Dock equipment 0/Fish crate base","Casa 0/"+table,
                "Posto de investigacao/Table","Comercio local/Table","Capela secundaria/Table",
                "Residencia norte 0/Table","Residencia norte 7/Table","Abandoned cabin/Old table",
                "Residencia norte 3/Table","Posto de investigacao/RC1161 Details/Outdoor radio station/Radio table"};
            float[] offsets={-.24f,-.75f,.55f,-.57f,-.41f,.16f,.13f,.54f,-.31f,.32f,-.32f,.31f,-.32f,.46f,.32f,-.59f};
            for(int i=0;i<paths.Length;i++)
                Place(inv.Item(i),Find(paths[i]),offsets[i],i==5?photo:i==4||i==12?map:letter,i);
            string[] optional={"Armazem abandonado","Residencia isolada A","Residencia isolada B"};
            for(int i=0;i<3;i++)Place(archive.documents[i],Find(optional[i]+"/Work bench"),-.32f,letter,16+i);
            var stands=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true))
                .Where(t=>t.name.StartsWith("Evidence stand ")||t.name=="Field archive stand"||t.name=="Archive stand").ToArray();
            foreach(var stand in stands)
            {
                if(stand.GetComponentsInChildren<MonoBehaviour>(true).Length!=0||
                    inv.evidence.Concat(extra.clues).Concat(archive.documents).Any(p=>p.IsChildOf(stand)))
                    throw new InvalidDataException(stand.name);
                Object.DestroyImmediate(stand.gameObject);
            }
            Debug.Log($"RC150 suportes removidos {stands.Length}");
            Physics.SyncTransforms();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
            AssetDatabase.SaveAssets();
            Audit();
        }

        public static void TestProgression()
        {
            var inv=Object.FindFirstObjectByType<Investigation11>();
            var display=Object.FindFirstObjectByType<RetroDisplay36>();
            if(!display||!display.retroShader||!display.retroShader.isSupported)
                throw new InvalidDataException("Filtro ausente");
            for(int mode=0;mode<3;mode++)
            {
                display.SetFilter(mode);
                if(display.retro!=(mode!=2)||display.dithering!=(mode==0)||display.analog!=(mode==0))
                    throw new InvalidDataException("Filtro "+mode);
            }
            display.SetFilter(PlayerPrefs.GetInt("Colares.Filter",0));
            Debug.Log("RC150 configurações dos 3 filtros aprovadas");
            string prefix="Colares.QA."+Guid.NewGuid().ToString("N")+".";
            try
            {
                PlayerPrefs.SetInt(prefix+"Progress",8);
                PlayerPrefs.SetInt(prefix+"Expansion19",2);
                inv.LoadDocuments(prefix);
                if(inv.Total!=10||!inv.Has(9)||inv.Has(10))throw new InvalidDataException("Migração");
                inv.RestoreMask(0);
                int[] order={15,5,11,0,13,7,14,9,3,12,2,10,8,1,6,4};
                int mask=0;
                for(int i=0;i<order.Length;i++)
                {
                    int id=order[i];
                    if(!inv.Register(id)||inv.Register(id))throw new InvalidDataException("Duplicação "+id);
                    mask|=1<<id;
                    inv.SaveDocuments(prefix);
                    inv.RestoreMask(0);
                    inv.LoadDocuments(prefix);
                    if(inv.Total!=i+1||Narrative121.Chapter(inv.collected,inv.expansion.progress)!=Math.Min(7,(i+1)/2))
                        throw new InvalidDataException("Capítulo "+i);
                    for(int j=0;j<16;j++)
                        if(inv.Has(j)!=((mask&(1<<j))!=0)||inv.Has(j)==inv.Item(j).gameObject.activeSelf)
                            throw new InvalidDataException("Registro "+j);
                    for(int row=0;row<inv.Total;row++)
                        if(!inv.Has(inv.DocumentAt(row)))throw new InvalidDataException("Bolsa "+row);
                }
                Debug.Log("RC150 migração, 16 coletas fora de ordem, duplicatas, persistência e 8 capítulos aprovados");
            }
            finally
            {
                foreach(string key in new[]{"Progress","Expansion19","Documents150"})PlayerPrefs.DeleteKey(prefix+key);
                inv.RestoreMask(0);
            }
        }

        static Transform Part(Transform parent,string name,Vector3 p, Vector3 size,Material mat,
            PrimitiveType shape=PrimitiveType.Cube, float tilt=0)
        {
            var obj=GameObject.CreatePrimitive(shape);
            obj.name=name;
            obj.transform.SetParent(parent,false);
            obj.transform.localPosition=p;
            obj.transform.localScale=size;
            obj.transform.localRotation=Quaternion.Euler(0,0,tilt);
            obj.GetComponent<Renderer>().sharedMaterial=mat;
            Object.DestroyImmediate(obj.GetComponent<Collider>());
            return obj.transform;
        }

        static void Sign(Transform parent,string letters,Vector3 point,float width,Color background)
        {
            // Painted five-column lettering on the shopfront, in the local building axes.
            var alphabet=new Dictionary<char,string>{
                {'A',"0E11111F111111"},{'B',"1E11111E11111E"},{'C',"0F10101010100F"},
                {'D',"1E11111111111E"},{'E',"1F10101E10101F"},{'F',"1F10101E101010"},
                {'G',"0F10101711110F"},{'H',"1111111F111111"},{'I',"0E04040404040E"},
                {'J',"0702020212120C"},{'K',"11121418141211"},{'L',"1010101010101F"},
                {'M',"111B1515111111"},{'N',"11191513111111"},{'O',"0E11111111110E"},
                {'P',"1E11111E101010"},{'Q',"0E11111115120D"},{'R',"1E11111E141211"},
                {'S',"0F10100E01011E"},{'T',"1F040404040404"},{'U',"1111111111110E"},
                {'V',"11111111110A04"},{'X',"11110A040A1111"},{'Z',"1F01020408101F"}
            };
            int w=letters.Length*6+5;
            var tex=new Texture2D(w,13,TextureFormat.RGB24,false){filterMode=FilterMode.Point};
            for(int y=0;y<13;y++)
            for(int x=0;x<w;x++)
            {
                int index=(x-3)/6;
                bool letter=x>=3&&index<letters.Length&&y>=3&&y<10&&letters[index]!=' '&&
                    (Convert.ToInt32(alphabet[letters[index]].Substring((9-y)*2,2),16)&(16>>((x-3)%6)))!=0;
                var c=letter?new Color(.98f,.86f,.61f):background;
                if(y==1||y==11)c=Color.Lerp(c,Color.white,.45f);
                tex.SetPixel(x,y,c*(.78f+.22f*Mathf.PerlinNoise(x*.15f,y*1.4f)));
            }
            tex.Apply();
            var mat=Paint(letters,Color.white,Keep(tex,letters+".asset"));
            mat.EnableKeyword("_EMISSION");
            mat.SetTexture("_EmissionMap",mat.mainTexture);
            mat.SetColor("_EmissionColor",new Color(.22f,.18f,.13f));
            EditorUtility.SetDirty(mat);
            Part(parent,letters,point,new Vector3(width,width*13/w,1),mat,PrimitiveType.Quad);
        }

        static void Paths(Transform group,Material mud)
        {
            var vertices=new List<Vector3>();
            var triangles=new List<int>();
            var uv=new List<Vector2>();
            void Trail(Vector3 from,Vector3 to,float halfWidth)
            {
                var side=Vector3.Cross(Vector3.up,(to-from).normalized);
                int steps=Mathf.CeilToInt(Vector3.Distance(from,to)*2);
                int previous=-1;
                for(int i=0;i<=steps;i++)
                {
                    float t=i/(float)steps;
                    Vector3 p=Vector3.Lerp(from,to,t)+side*(Mathf.Sin(t*Mathf.PI)*.52f);
                    int count=vertices.Count;
                    foreach(int sign in new[]{-1,1})
                    {
                        Vector3 edge=p+side*sign*(halfWidth+.21f*Mathf.PerlinNoise(p.x*.8f+sign,p.z*.6f));
                        float top=float.NegativeInfinity;
                        foreach(var hit in Physics.RaycastAll(edge+Vector3.up*2,Vector3.down,4,~0,QueryTriggerInteraction.Ignore))
                        {
                            string n=hit.collider.name.ToLowerInvariant();
                            if(n.Contains("terrain")||n.Contains("trail")||n=="land"||n.Contains("street")||n=="pier path")
                                top=Mathf.Max(top,hit.point.y);
                        }
                        if(float.IsNegativeInfinity(top))break;
                        edge.y=top+.018f;
                        vertices.Add(edge);uv.Add(new Vector2(edge.x,edge.z)*.48f);
                    }
                    if(vertices.Count!=count+2){previous=-1;continue;}
                    if(previous>=0)triangles.AddRange(new[]{previous,count,previous+1,previous+1,count,count+1});
                    previous=count;
                }
            }
            foreach(Transform h in Find("Village homes"))
            {
                if(!h.name.StartsWith("Casa "))continue;
                float x=Mathf.Sign(h.position.x);
                Trail(new Vector3(x*3.3f,0,h.position.z+.4f),new Vector3(x*7.2f,0,h.position.z),.62f);
            }
            Trail(new Vector3(-51,0,-32),new Vector3(-51,0,-16),.78f);
            Trail(new Vector3(-51,0,-16),new Vector3(-49.3f,0,-16),.65f);
            Trail(new Vector3(-1.8f,0,107),new Vector3(-12,0,109.6f),.83f);
            Trail(new Vector3(1.8f,0,107),new Vector3(12,0,110),.9f);
            var mesh=new Mesh();
            mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.SetUVs(0,uv);
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            var trail=new GameObject("Caminhos da comunidade");
            trail.transform.SetParent(group,false);
            trail.AddComponent<MeshFilter>().sharedMesh=Keep(mesh,"Caminhos.asset");
            trail.AddComponent<MeshRenderer>().sharedMaterial=mud;
            Debug.Log($"RC150 caminhos {triangles.Count/3} triângulos");
        }
        static void Furnish(Transform house,int style,Material wood,Material canvas,Material clay)
        {
            var root=new GameObject("Vida doméstica").transform;
            root.SetParent(house,false);
            float side=style%2==0?-1:1;
            root.localPosition=new Vector3(side*2.15f,.24f,-.15f);
            if(style%3==0)
            {
                // The sagging hammock is woven between two timber uprights.
                foreach(float z in new[]{-1.24f,1.24f})
                    Part(root,"Esteio",new Vector3(0,1.34f,z),new Vector3(.09f,2.68f,.09f),wood);
                var mesh=new Mesh();
                var v=new List<Vector3>();var t=new List<int>();var uv=new List<Vector2>();
                for(int i=0;i<=12;i++)
                {
                    float u=i/12f, span=Mathf.Sin(u*Mathf.PI);
                    for(int j=-1;j<=1;j++)
                    {
                        v.Add(new Vector3(j*(.015f+.36f*span),1.51f-span*(.95f-.18f*j*j),Mathf.Lerp(-1.24f,1.24f,u)));
                        uv.Add(new Vector2((j+1)*.5f,u));
                    }
                    if(i==0)continue;
                    for(int j=0;j<2;j++)
                    {
                        int a=(i-1)*3+j;
                        t.AddRange(new[]{a,a+3,a+1,a+1,a+3,a+4});
                    }
                }
                mesh.SetVertices(v);mesh.SetTriangles(t,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();
                root.gameObject.AddComponent<MeshFilter>().sharedMesh=Keep(mesh,"Rede"+style+".asset");
                root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=canvas;
            }
            else
            {
                for(int j=0;j<3;j++)
                    Part(root,"Assento",new Vector3((j-1)*.143f,.43f,0),new Vector3(.135f,.065f,1.6f),wood);
                foreach(float z in new[]{-.62f,.62f})
                    Part(root,"Pé do banco",new Vector3(0,.21f,z),new Vector3(.35f,.42f,.11f),wood);
                for(int i=0;i<1+style%3;i++)
                {
                    var p=new Vector3(0,.59f,-.46f+i*.36f);
                    Part(root,"Pote",p,new Vector3(.24f,.265f,.24f),clay,PrimitiveType.Sphere);
                    Part(root,"Boca de barro",p+Vector3.up*.122f,new Vector3(.17f,.038f,.17f),clay,PrimitiveType.Cylinder);
                }
            }
        }

        public static void Community()
        {
            var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
            if(GameObject.Find("Comunidade 1977"))throw new InvalidOperationException("Comunidade já integrada.");
            Audit();
            scene=EditorSceneManager.OpenScene(Immersion149.Destination);
            var group=new GameObject("Comunidade 1977").transform;
            var wood=Find("Casa 0/RC06 Interior/Dining table/Top").GetComponent<Renderer>().sharedMaterial;
            var mud=Find("RC1483 Residential paths").GetComponent<Renderer>().sharedMaterial;
            var canvas=Paint("Algodão",new Color(.66f,.53f,.33f));
            canvas.SetFloat("_Cull",0);
            var clay=Paint("Barro",new Color(.58f,.23f,.11f));
            var blue=Paint("Anil",new Color(.18f,.37f,.42f));
            var green=Paint("Folha",new Color(.22f,.43f,.19f));
            Paths(group,mud);
            foreach(Transform knot in Find("Dock equipment 0"))
                if(knot.name=="Mooring rope")knot.localPosition+=Vector3.left*.14f;
            var church=Find("Capela secundaria");
            var shop=Find("Comercio local");
            var post=Find("Posto de investigacao");
            Sign(shop,"VENDA",new Vector3(0,2.43f,-3.35f),1.62f,new Color(.39f,.11f,.07f));
            Sign(post,"POSTO",new Vector3(0,2.43f,-3.84f),1.6f,new Color(.05f,.26f,.28f));
            foreach(var house in new[]{shop,post,church})
            {
                var lintel=house.Find("Door lintel");
                var reference=Find("Residencia norte 0/Door hinge");
                if(!house.GetComponentInChildren<HouseDoor91>(true))
                {
                    var door=Object.Instantiate(reference,house,false);
                    door.name="Door hinge";
                    var p=reference.localPosition;
                    p.z=lintel.localPosition.z-.16f;
                    door.localPosition=p;
                }
            }
            var cross=new GameObject("Cruzeiro").transform;
            cross.SetParent(church,false);
            cross.localPosition=new Vector3(0,3.68f,-4.2f);
            Part(cross,"Madeiro",new Vector3(0,.95f,0),new Vector3(.18f,2.3f,.16f),wood);
            Part(cross,"Travessa",new Vector3(0,1.52f,0),new Vector3(1.25f,.17f,.17f),wood);
            for(int i=-5;i<=5;i++)
            {
                var strip=Part(shop,"Toldo",new Vector3(i*.57f,2.82f,-4.02f),new Vector3(.57f,.065f,2.14f),i%2==0?canvas:blue);
                strip.localRotation=Quaternion.Euler(-10,0,0);
                Part(shop,"Bainha",new Vector3(i*.57f,2.55f,-5.06f),new Vector3(.57f,.21f,.048f),i%2==0?canvas:blue);
            }
            var old=shop.Find("RC116 Facade/Sloped porch roof");
            if(old)old.gameObject.SetActive(false);
            foreach(int side in new[]{-1,1})
            {
                Part(shop,"Pilar da venda",new Vector3(side*2.9f,1.31f,-5),new Vector3(.135f,2.75f,.135f),wood);
                for(int row=0;row<2;row++)
                for(int j=0;j<4;j++)
                {
                    var pos=new Vector3(side*(1.55f+j*.34f),.13f,-4.64f+row*.35f);
                    Part(shop,"Paneiro",pos,new Vector3(.34f,.17f,.34f),wood,PrimitiveType.Cylinder);
                    for(int k=0;k<3;k++)
                        Part(shop,"Fruto",pos+new Vector3((k-1)*.085f,.18f,k%2*.08f),new Vector3(.13f,.14f,.15f),side==1?green:clay,PrimitiveType.Sphere);
                }
            }
            for(int i=0;i<8;i++)Furnish(Find("Residencia norte "+i),i,wood,i==3?blue:canvas,clay);
            Furnish(post,4,wood,canvas,clay);
            var home=Find("Casa 0/RC06 Interior");
            Part(home,"Mala de viagem",new Vector3(-2.54f,.215f,-.42f),new Vector3(.47f,.43f,.78f),wood);
            foreach(float z in new[]{-.65f,-.18f})
                Part(home,"Correia",new Vector3(-2.54f,.218f,z),new Vector3(.48f,.44f,.05f),canvas);
            var residents=Object.FindObjectsByType<VillageResident10>(FindObjectsSortMode.None);
            string[] accounts={
                "Eu puxava a malhadeira quando vi o brilho. Daquele lado só dava pra ouvir a água batendo no casco. Deixei o papel lá no barracão.",
                "Da janela vi o terreiro clarear. A vizinha diz que veio do rio, mas a minha janela só dá pra rua.",
                "A música sumiu no meio do refrão. Anotei a hora e deixei o papel junto do rádio, na primeira casa à direita.",
                "Quando a chuva parou, ouvi a chave bater na porta da capela. O zelador guardou o caderno lá dentro.",
                "Passei a ponte do igarapé e vi um clarão entre as folhas. Quem conhece o atalho mora na última casa à direita, lá pro norte.",
                "No posto, cada família chegou numa hora. Se copiar a folha, seu Miguel, deixe os nomes de fora."
            };
            foreach(var person in residents)
            {
                int id=Objectives1201.ResidentIndex(person.residentName);
                if(id>=0)person.testimony=accounts[id];
            }
            foreach(Transform roof in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>()))
            {
                if(roof.name!="Roof"||!roof.TryGetComponent<MeshRenderer>(out var renderer)||!renderer.enabled)continue;
                if(!roof.GetComponent<Collider>() && roof.GetComponent<MeshFilter>().sharedMesh.name=="Cube")
                    roof.gameObject.AddComponent<BoxCollider>();
            }
            foreach(Transform boat in Find("RC07 Waterfront"))
            {
                if(!boat.name.StartsWith("Fishing canoe "))continue;
                var equipment=Find("Canoe equipment "+boat.name.Substring("Fishing canoe ".Length));
                equipment.SetParent(boat,true);
                var paddle=Part(boat,"Remo de itaúba",new Vector3(.12f,.16f,.26f),new Vector3(.044f,.044f,2.24f),wood);
                paddle.localRotation=Quaternion.Euler(0,16,0);
                var blade=Part(boat,"Pá do remo",paddle.localPosition+paddle.localRotation*Vector3.forward*.97f,new Vector3(.18f,.055f,.54f),wood,PrimitiveType.Sphere);
                blade.localRotation=paddle.localRotation;
            }
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
            Audit();
        }

        public static void Dress()
        {
            var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
            var people=Object.FindObjectsByType<VillageResident10>(FindObjectsSortMode.None);
            var wood=Find("Casa 0/RC06 Interior/Dining table/Top").GetComponent<Renderer>().sharedMaterial;
            var indigo=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Anil.mat");
            var cotton=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Algodão.mat");
            var clay=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Barro.mat");
            var paths=new[]{
                new Vector4(-43,-32,-51,-32),new Vector4(5,-49,2,-42),
                new Vector4(4,-64,2,-60),new Vector4(-2,171,1,175),
                new Vector4(8,1,16,0),new Vector4(-9,109,-3,108)
            };
            foreach(var person in people)
            {
                int id=Objectives1201.ResidentIndex(person.residentName);
                var path=paths[id];
                person.transform.position=Foot(path.x,path.y);
                person.destination=Foot(path.z,path.w);
                var spine=person.transform.Find("Spine");
                if(!spine || spine.Find("Traje"))continue;
                var attire=new GameObject("Traje").transform;
                attire.SetParent(spine,false);
                if(id==1||id==5)
                {
                    var mat=id==1?cotton:indigo;
                    Part(attire,"Avental",new Vector3(0,-.05f,.148f),new Vector3(.36f,.45f,.023f),mat);
                    Part(attire,"Peitilho",new Vector3(0,.24f,.154f),new Vector3(.235f,.24f,.018f),mat);
                    foreach(int side in new[]{-1,1})
                        Part(attire,"Alça",new Vector3(.098f*side,.41f,.14f),new Vector3(.028f,.17f,.022f),mat,PrimitiveType.Cube,-14*side);
                    Part(attire,"Bolso",new Vector3(.065f,-.002f,.166f),new Vector3(.15f,.11f,.015f),id==1?clay:cotton);
                }
                else if(id==3||id==4)
                {
                    Part(attire,"Alça de lona",new Vector3(0,.26f,.161f),new Vector3(.049f,.63f,.022f),wood,PrimitiveType.Cube,34);
                    Part(attire,"Bolsa",new Vector3(.165f,-.035f,.15f),new Vector3(.23f,.22f,.095f),id==4?cotton:indigo);
                    Part(attire,"Aba",new Vector3(.165f,.015f,.204f),new Vector3(.24f,.091f,.012f),wood);
                }
                else
                {
                    var cloth=id==0?clay:indigo;
                    Part(attire,"Lenço",new Vector3(0,.486f,.02f),new Vector3(.34f,.095f,.26f),cloth,PrimitiveType.Sphere);
                    Part(attire,"Nó",new Vector3(.045f,.456f,.15f),new Vector3(.065f,.06f,.062f),cloth,PrimitiveType.Sphere);
                    Part(attire,"Ponta",new Vector3(.065f,.39f,.156f),new Vector3(.053f,.14f,.02f),cloth,PrimitiveType.Cube,18);
                }
            }
            var rain=Object.FindFirstObjectByType<AtmosphericWeather26>();
            var other=Object.FindFirstObjectByType<AmazonWeather082>();
            if(rain && other && rain.rain==other.rain)other.enabled=false;
            int shelters=0;
            var houses=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>())
                .Where(t=>t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte ")||
                    t.name=="Capela secundaria"||t.name=="Comercio local"||t.name=="Posto de investigacao").ToArray();
            foreach(var house in houses)
            {
                if(!house.Find("Ceiling for rain"))
                {
                    var ceiling=new GameObject("Ceiling for rain").AddComponent<BoxCollider>();
                    ceiling.transform.SetParent(house,false);
                    var floor=house.Find("Floor");
                    ceiling.size=floor ? new Vector3(floor.localScale.x,.06f,floor.localScale.z) : new Vector3(6.7f,.06f,6);
                    ceiling.transform.localPosition=Vector3.up*(floor?3.08f:3.37f);
                }
                shelters++;
            }
            foreach(Transform boat in Find("RC07 Waterfront"))
            {
                if(!boat.name.StartsWith("Fishing canoe "))continue;
                foreach(string n in new[]{"Paddle","Paddle blade"})
                {
                    var paddle=boat.Find(n);
                    if(paddle)paddle.gameObject.SetActive(false);
                }
                if(!boat.GetComponent<CanoeMotion25>())boat.gameObject.AddComponent<CanoeMotion25>();
            }
            var river=Find("River").GetComponent<Renderer>();
            var horizon=Find("Continuous horizon water").GetComponent<Renderer>();
            var water=AssetDatabase.LoadAssetAtPath<Material>("Assets/Colares/Generated/RC25/River25.mat");
            if(!water || water.shader.name!="Colares/River25")throw new InvalidDataException("Shader do estuário");
            river.sharedMaterial=horizon.sharedMaterial=water;
            Physics.SyncTransforms();
            var test=typeof(AtmosphericWeather26).GetMethod("Sheltered",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
            int dry=0;
            foreach(var h in houses)
                if((bool)test.Invoke(rain,new object[]{h.position+Vector3.up*2.22f}))dry++;
            Debug.Log($"RC150 detector de chuva {dry}/{shelters}, moradores {people.Length}, rio {water.shader.name}");
            if(dry!=shelters || dry<24)throw new InvalidDataException("Abrigos");
            if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
            Audit();
            Preview();
        }

        static Vector3 Foot(float x,float z)
        {
            var p=new Vector3(x,2,z);
            foreach(var hit in Physics.RaycastAll(p,Vector3.down,3).OrderBy(h=>h.distance))
            {
                if(hit.normal.y>.75f && hit.point.y<.4f && !Physics.CheckCapsule(hit.point+Vector3.up*.4f,hit.point+Vector3.up*1.5f,.25f))
                    return hit.point+Vector3.up*.02f;
            }
            throw new InvalidDataException("Rota de morador: "+p);
        }

        public static void FinishWaterfront()
        {
            var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
            var lines=Find("RC1272 Waterfront details").Cast<Transform>()
                .Where(t=>t.name=="Mooring rope").OrderByDescending(t=>t.position.x).ToArray();
            if(lines.Length!=6)throw new InvalidDataException("Amarras");
            for(int i=0;i<3;i++)
            {
                var boat=Find("RC07 Waterfront/Fishing canoe "+i);
                // Pivot around the bow, retaining the attachment points on the pier.
                var bollard=new Vector3(-56.65f-i*4.045f,.75f,-33.55f);
                var bow=bollard+new Vector3(-.23f,-.65f,-1.54f-i*.29f);
                boat.rotation=Quaternion.Euler(0,new[]{32f,16f,25f}[i],0);
                boat.position=bow-boat.rotation*new Vector3(0,.22f,2.35f);
                var sag=(bollard+bow)*.5f-Vector3.up*.13f;
                for(int j=0;j<2;j++)
                {
                    var line=lines[2*i+j];
                    Vector3 a=j==0?bollard:sag,b=j==0?sag:bow;
                    line.position=(a+b)*.5f;
                    line.up=b-a;
                    line.localScale=new Vector3(.035f,(b-a).magnitude*.5f,.035f);
                }
            }
            var shop=Find("Comercio local");
            shop.Find("VENDA").localPosition=new Vector3(0,2.64f,-5.13f);
            foreach(var house in new[]{shop,Find("Posto de investigacao"),Find("Capela secundaria")})
            {
                if(house.Find("Luz da entrada"))continue;
                var lamp=new GameObject("Luz da entrada").AddComponent<Light>();
                lamp.transform.SetParent(house,false);
                lamp.transform.localPosition=new Vector3(-1.26f,2.08f,-4.86f);
                lamp.type=LightType.Point;
                lamp.color=new Color(1,.73f,.45f);
                lamp.range=5.6f;
                lamp.intensity=2.4f;
                lamp.shadows=LightShadows.None;
            }
            if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
            Audit();
            Preview();
        }

        public static void Riverbank()
        {
            var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
            var group=Find("Comunidade 1977");
            var soil=Find("RC1483 Residential paths").GetComponent<Renderer>().sharedMaterial;
            var grass=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Folha.mat");
            var random=new System.Random(1977);
            float Next()=>(float)random.NextDouble();
            // Separate stretches so the camera can discard the rest of the shore.
            for(int section=0;section<10;section++)
            {
                string label="Várzea "+section;
                var edge=group.Find(label);
                if(!edge)
                {
                    edge=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider)).transform;
                    edge.SetParent(group,false);
                }
                var verts=new List<Vector3>();
                var uv=new List<Vector2>();
                var ground=new List<int>();
                var surface=new List<Vector3>();
                var leaves=new List<int>();
                void Point(Vector3 p){verts.Add(p);uv.Add(new Vector2(p.x,p.z)*.36f);}
                int last=-1;
                for(int i=0;i<=74;i++)
                {
                    float z=-90+37*section+.5f*i;
                    float nearDock=Mathf.SmoothStep(0,1,Mathf.Clamp01((Mathf.Abs(z+32)-7)/6));
                    float width=.51f+Mathf.PerlinNoise(z*.21f,6.74f)*(.85f+nearDock*2.1f);
                    float hump=Mathf.PerlinNoise(z*.37f,7.24f);
                    int row=verts.Count;
                    Point(new Vector3(-54.47f,-.083f,z));
                    Point(new Vector3(-55.06f,-.034f+hump*.095f,z));
                    Point(new Vector3(-55-width*.67f,-.158f+hump*.1f,z));
                    Point(new Vector3(-55-width,-.41f,z));
                    surface.AddRange(verts.GetRange(row,4));
                    if(last>=0)
                        for(int k=0;k<3;k++)
                            ground.AddRange(new[]{last+k,last+k+1,row+k,row+k,last+k+1,row+k+1});
                    last=row;
                    if(i==74||Mathf.Abs(z+32)<2.4f||Next()>.62f||hump<.38f)continue;
                    Vector3 root=Vector3.Lerp(verts[row+1],verts[row+2],Next()*.88f);
                    for(int stem=0;stem<9;stem++)
                    {
                        Vector3 dir=Quaternion.Euler(0,360*Next(),0)*Vector3.right;
                        Vector3 cross=Vector3.Cross(dir,Vector3.up)*(.018f+.042f*Next());
                        Vector3 start=root+dir*Next()*.16f-Vector3.up*.045f;
                        Vector3 up=Vector3.up*(.25f+Next()*.6f);
                        Vector3 mid=start+dir*.12f+up*.65f;
                        int a=verts.Count;
                        Point(start-cross);Point(start+cross);Point(mid-cross);Point(mid+cross);
                        Point(start+up+dir*(.17f+Next()*.29f));
                        leaves.AddRange(new[]{a,a+1,a+2,a+2,a+1,a+3,a+2,a+3,a+4,
                            a+2,a+1,a,a+3,a+1,a+2,a+4,a+3,a+2});
                    }
                }
                var mesh=new Mesh{name=label,subMeshCount=2};
                mesh.SetVertices(verts);mesh.SetUVs(0,uv);
                mesh.SetTriangles(ground,0);mesh.SetTriangles(leaves,1);mesh.RecalculateNormals();
                edge.GetComponent<MeshFilter>().sharedMesh=Keep(mesh,"Margem"+section+".asset");
                edge.GetComponent<MeshRenderer>().sharedMaterials=new[]{soil,grass};
                var shell=new Mesh{name=label+" solo"};
                shell.SetVertices(surface);
                var faces=new List<int>();
                for(int row=4;row<surface.Count;row+=4)
                    for(int a=row;a<row+3;a++)
                        faces.AddRange(new[]{a-4,a-3,a,a,a-3,a+1});
                shell.SetTriangles(faces,0);
                edge.GetComponent<MeshCollider>().sharedMesh=Keep(shell,"Solo"+section+".asset");
            }
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
            Audit();
            Preview();
        }

        public static void Preview()
        {
            EditorSceneManager.OpenScene(Immersion149.Destination);
            var boats=Find("RC07 Waterfront").Cast<Transform>().Where(t=>t.name.StartsWith("Fishing canoe ")).ToArray();
            var cuts=new Matrix4x4[8];
            for(int i=0;i<boats.Length;i++)cuts[i]=boats[i].worldToLocalMatrix;
            Shader.SetGlobalMatrixArray("_WorldToCanoe",cuts);
            Shader.SetGlobalFloat("_CanoeCutCount",boats.Length);
            var view=new GameObject("Câmera de inspeção").AddComponent<Camera>();
            var rt=RenderTexture.GetTemporary(960,540,24);
            var prior=RenderTexture.active;
            var pic=new Texture2D(960,540,TextureFormat.RGB24,false);
            void Shot(string name,Vector3 origin,Vector3 target)
            {
                view.transform.position=origin;
                view.transform.LookAt(target);
                view.Render();
                RenderTexture.active=rt;
                pic.ReadPixels(new Rect(0,0,960,540),0,0);
                pic.Apply();
                File.WriteAllBytes("QA/RC150-"+name+".png",pic.EncodeToPNG());
            }
            try
            {
                view.targetTexture=rt;
                view.transform.position=new Vector3(8,1.65f,104);
                view.Render();
                Shot("venda",view.transform.position,new Vector3(12,1.7f,112));
                Shot("trapiche",new Vector3(-62,8,-31),new Vector3(-62,0,-37));
                Shot("margem",new Vector3(-59,2.2f,-32),new Vector3(-54,.4f,-22));
                Shot("posto",new Vector3(-8,1.65f,104),new Vector3(-12,1.7f,112));
                Shot("rua",new Vector3(0,2.1f,-69),new Vector3(-1,1.4f,-50));
                var card=Object.FindFirstObjectByType<Investigation11>().Item(0);
                Shot("carta",card.position+new Vector3(0,.75f,.77f),card.position);
            }
            finally
            {
                view.targetTexture=null;
                RenderTexture.active=prior;
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(pic);
                Object.DestroyImmediate(view.gameObject);
            }
        }

        public static void Audit()
        {
            Immersion149.Verify();
            var inv=Object.FindFirstObjectByType<Investigation11>();
            File.WriteAllLines("QA/RC150-deps.tmp",AssetDatabase.GetDependencies(Immersion149.Destination,true)
                .Where(p=>p.StartsWith("Assets/")));
            var all=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(g=>g.GetComponentsInChildren<Transform>(true));
            if(all.Any(t=>t.name.StartsWith("Evidence stand ")||t.name=="Field archive stand"||t.name=="Archive stand"))
                throw new InvalidDataException("Suporte de demonstração");
            var archive=Object.FindFirstObjectByType<OptionalArchive68>();
            var items=Enumerable.Range(0,16).Select(inv.Item).Concat(archive.documents).Distinct().ToArray();
            int expected=GameObject.Find("Caminhos 157")?24:GameObject.Find("Encomendas 156")?21:19;
            if(archive.titles.Length!=archive.documents.Length||archive.notes.Length!=archive.documents.Length||
               items.Length!=expected||items.Any(t=>!t||!t.gameObject.activeInHierarchy))
                throw new InvalidDataException("Pistas ausentes ou repetidas");
            Physics.SyncTransforms();
            var camera=new GameObject("Teste de alcance").AddComponent<Camera>();
            camera.enabled=false;
            if(inv.Length!=16||inv.expansion.original!=inv||inv.locations.Length!=16)throw new InvalidDataException("Registros");
            int ok=0;
            for(int id=0;id<items.Length;id++)
            {
                var point=items[id].position;
                bool clear=false;
                for(int i=0;i<24 && !clear;i++)
                {
                    Vector3 foot=point+Quaternion.Euler(0,i*15,0)*Vector3.forward*1.12f;
                    if(!Physics.Raycast(foot+Vector3.up*.2f,Vector3.down,out var hit,2.8f,~0,QueryTriggerInteraction.Ignore))continue;
                    float clearance=hit.collider.name=="Deck plank"?.05f:.2f;
                    if(hit.point.y>point.y-clearance||hit.normal.y<.75f)continue;
                    if(Physics.CheckCapsule(hit.point+Vector3.up*.37f,hit.point+Vector3.up*1.5f,.3f))continue;
                    camera.transform.position=hit.point+Vector3.up*1.65f;
                    camera.transform.LookAt(point);
                    clear=id<16 ? inv.Aim(camera)==id :
                        inv.Aim(camera)<0&&Physics.Raycast(camera.transform.position,camera.transform.forward,out var doc,3,~0,QueryTriggerInteraction.Ignore)
                        && (doc.transform==items[id]||doc.transform.IsChildOf(items[id]));
                }
                if(clear)ok++;
                else Debug.LogWarning($"RC150 inacessível {id} {point}");
            }
            Object.DestroyImmediate(camera.gameObject);
            Debug.Log($"RC150 visada de pé {ok}/{expected}");
            if(ok!=expected)throw new InvalidDataException("Rever acesso");
        }
    }
}
