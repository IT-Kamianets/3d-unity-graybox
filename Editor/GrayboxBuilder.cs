using UnityEditor;
using UnityEngine;

namespace ITKamianets.Engine.Graybox.EditorTools
{
	/// <summary>
	/// The few helpers every scene builder wants: a primitive in a given place and size, a box that keeps its
	/// collider, and a plain coloured URP material saved as an asset (made once, updated on the next run).
	/// </summary>
	public static class GrayboxBuilder
	{
		public const string DefaultMaterialDirectory = "Assets/Materials";

		/// <summary>
		/// A primitive under <paramref name="parent"/> at a local position and scale. It has no collider unless
		/// <paramref name="keepCollider"/>, so decoration never gets in the way.
		/// </summary>
		public static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material, bool keepCollider = false)
		{
			var primitive = GameObject.CreatePrimitive(type);
			primitive.name = name;
			primitive.transform.SetParent(parent, false);
			primitive.transform.localPosition = position;
			primitive.transform.localScale = scale;
			primitive.GetComponent<Renderer>().sharedMaterial = material;
			if (!keepCollider) Object.DestroyImmediate(primitive.GetComponent<Collider>());
			return primitive;
		}

		/// <summary>A cube that keeps its collider: floors, walls, anything to stand on or bump into.</summary>
		public static GameObject Box(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
		{
			return Prim(PrimitiveType.Cube, name, parent, position, scale, material, true);
		}

		/// <summary>
		/// A plain URP Lit material of one colour, saved as <c>&lt;directory&gt;/&lt;name&gt;.mat</c>. Running again
		/// with the same name updates the colour of the same asset.
		/// </summary>
		public static Material Mat(string name, Color colour, string directory = DefaultMaterialDirectory, float smoothness = 0.12f)
		{
			EnsureFolder(directory);
			var path = directory + "/" + name + ".mat";
			var material = AssetDatabase.LoadAssetAtPath<Material>(path);
			if (material == null)
			{
				material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
				AssetDatabase.CreateAsset(material, path);
			}
			material.SetColor("_BaseColor", colour);
			material.color = colour;
			material.SetFloat("_Smoothness", smoothness);
			material.SetFloat("_Metallic", 0f);
			EditorUtility.SetDirty(material);
			return material;
		}

		/// <summary>The depth-tested world text shader shipped in this package (<c>ITKP/WorldText</c>).</summary>
		public static Shader WorldTextShader => Shader.Find("ITKP/WorldText");

		// One world text material per font and folder: each font has its own atlas texture.
		static readonly System.Collections.Generic.Dictionary<string, Material> WorldTextMaterials = new System.Collections.Generic.Dictionary<string, Material>();

		/// <summary>
		/// The material world text (TextMesh) is drawn with: the built-in font shader ignores depth, so text shows through walls;
		/// <c>ITKP/WorldText</c> (in this package) is depth-tested. Saved as <c>&lt;directory&gt;/WorldText.mat</c> for the
		/// built-in font and <c>&lt;directory&gt;/WorldText-&lt;font&gt;.mat</c> for any other.
		/// </summary>
		public static Material WorldTextMaterial(Font font, string directory = DefaultMaterialDirectory)
		{
			var builtIn = font == null || font.name == "LegacyRuntime" || font.name == "Arial";
			var fileName = builtIn ? "WorldText" : "WorldText-" + SafeName(font.name);
			var path = directory + "/" + fileName + ".mat";
			if (WorldTextMaterials.TryGetValue(path, out var cached) && cached != null) return cached;

			var material = AssetDatabase.LoadAssetAtPath<Material>(path);
			if (material == null)
			{
				EnsureFolder(directory);
				material = font != null ? new Material(font.material) : new Material(WorldTextShader);
				AssetDatabase.CreateAsset(material, path);
			}
			material.shader = WorldTextShader;
			if (font != null) material.mainTexture = font.material.mainTexture;
			EditorUtility.SetDirty(material);
			WorldTextMaterials[path] = material;
			return material;
		}

		static string SafeName(string name)
		{
			var chars = name.ToCharArray();
			for (var i = 0; i < chars.Length; i++)
				if (!char.IsLetterOrDigit(chars[i]) && chars[i] != '-' && chars[i] != '_') chars[i] = '_';
			return new string(chars);
		}

		/// <summary>Creates <paramref name="directory"/> (for example <c>Assets/Graybox/Materials</c>) and any missing parents through the AssetDatabase, so Unity knows about every folder.</summary>
		public static void EnsureFolder(string directory)
		{
			directory = directory.Replace(System.IO.Path.DirectorySeparatorChar, '/').TrimEnd('/');
			if (AssetDatabase.IsValidFolder(directory)) return;
			var slash = directory.LastIndexOf('/');
			if (slash <= 0) return;
			var parent = directory.Substring(0, slash);
			EnsureFolder(parent);
			AssetDatabase.CreateFolder(parent, directory.Substring(slash + 1));
		}

		/// <summary>
		/// A line of text in the world (a sign, a plaque). Its height is about size x fontSize / 10 metres, and it is readable from its own
		/// -z side. <paramref name="localPosition"/> and <paramref name="rotation"/> are local to <paramref name="parent"/>.
		/// </summary>
		public static TextMesh Text(Transform parent, string name, string text, Vector3 localPosition, Quaternion rotation, float size, Color colour, string materialDirectory = DefaultMaterialDirectory)
		{
			var go = new GameObject(name);
			go.transform.SetParent(parent, false);
			go.transform.localPosition = localPosition;
			go.transform.localRotation = rotation;
			var mesh = go.AddComponent<TextMesh>();
			mesh.text = text;
			mesh.characterSize = size;
			mesh.fontSize = 64;
			mesh.anchor = TextAnchor.MiddleCenter;
			mesh.alignment = TextAlignment.Center;
			mesh.color = colour;
			go.GetComponent<MeshRenderer>().sharedMaterial = WorldTextMaterial(mesh.font, materialDirectory);
			return mesh;
		}
	}
}
