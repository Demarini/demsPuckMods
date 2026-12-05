using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000251 RID: 593
public class GhostCopyPool
{
	// Token: 0x060012CA RID: 4810 RVA: 0x0002C0A9 File Offset: 0x0002A2A9
	public GhostCopyPool(Material material, string copyName)
	{
		this.material = material;
		this.copyName = copyName;
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x0002C0D8 File Offset: 0x0002A2D8
	public void Show(GameObject source, IReadOnlyList<GhostPose> poses, Vector3 solidLocalPosition, Vector3 clearLocalPosition)
	{
		if (source != this.copiedSource)
		{
			this.Clear();
		}
		this.copiedSource = source;
		for (int i = this.copies.Count - 1; i >= poses.Count; i--)
		{
			this.RemoveCopy(i);
		}
		while (this.copies.Count < poses.Count)
		{
			this.AddCopy(source.transform);
		}
		for (int j = 0; j < poses.Count; j++)
		{
			this.PlaceCopy(this.copies[j], poses[j], solidLocalPosition, clearLocalPosition);
		}
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x0002C174 File Offset: 0x0002A374
	public void Clear()
	{
		for (int i = this.copies.Count - 1; i >= 0; i--)
		{
			this.RemoveCopy(i);
		}
		this.copiedSource = null;
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x0002C1A8 File Offset: 0x0002A3A8
	private void PlaceCopy(GhostCopyPool.Copy copy, GhostPose pose, Vector3 solidLocalPosition, Vector3 clearLocalPosition)
	{
		copy.GameObject.transform.SetPositionAndRotation(pose.Position, pose.Rotation);
		this.propertyBlock.SetVector(GhostCopyPool.SolidPositionId, pose.Position + pose.Rotation * solidLocalPosition);
		this.propertyBlock.SetVector(GhostCopyPool.ClearPositionId, pose.Position + pose.Rotation * clearLocalPosition);
		for (int i = 0; i < copy.Renderers.Length; i++)
		{
			copy.Renderers[i].SetPropertyBlock(this.propertyBlock);
		}
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x0002C25C File Offset: 0x0002A45C
	private void AddCopy(Transform source)
	{
		GameObject gameObject = new GameObject(this.copyName);
		this.copies.Add(new GhostCopyPool.Copy(gameObject, MeshCopyUtils.CopyMeshes(source, gameObject.transform, this.material)));
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x0002C298 File Offset: 0x0002A498
	private void RemoveCopy(int index)
	{
		if (this.copies[index].GameObject != null)
		{
			Object.Destroy(this.copies[index].GameObject);
		}
		this.copies.RemoveAt(index);
	}

	// Token: 0x040006BA RID: 1722
	private static readonly int SolidPositionId = Shader.PropertyToID("_SolidPosition");

	// Token: 0x040006BB RID: 1723
	private static readonly int ClearPositionId = Shader.PropertyToID("_ClearPosition");

	// Token: 0x040006BC RID: 1724
	private readonly Material material;

	// Token: 0x040006BD RID: 1725
	private readonly string copyName;

	// Token: 0x040006BE RID: 1726
	private readonly List<GhostCopyPool.Copy> copies = new List<GhostCopyPool.Copy>();

	// Token: 0x040006BF RID: 1727
	private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

	// Token: 0x040006C0 RID: 1728
	private GameObject copiedSource;

	// Token: 0x02000252 RID: 594
	private readonly struct Copy : IEquatable<GhostCopyPool.Copy>
	{
		// Token: 0x060012D1 RID: 4817 RVA: 0x0002C306 File Offset: 0x0002A506
		public Copy(GameObject GameObject, Renderer[] Renderers)
		{
			this.GameObject = GameObject;
			this.Renderers = Renderers;
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x0002C316 File Offset: 0x0002A516
		// (set) Token: 0x060012D3 RID: 4819 RVA: 0x0002C31E File Offset: 0x0002A51E
		public GameObject GameObject { get; set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x0002C327 File Offset: 0x0002A527
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x0002C32F File Offset: 0x0002A52F
		public Renderer[] Renderers { get; set; }

		// Token: 0x060012D6 RID: 4822 RVA: 0x0002C338 File Offset: 0x0002A538
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Copy");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0002C384 File Offset: 0x0002A584
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("GameObject = ");
			builder.Append(this.GameObject);
			builder.Append(", Renderers = ");
			builder.Append(this.Renderers);
			return true;
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0002C3B9 File Offset: 0x0002A5B9
		[CompilerGenerated]
		public static bool operator !=(GhostCopyPool.Copy left, GhostCopyPool.Copy right)
		{
			return !(left == right);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0002C3C5 File Offset: 0x0002A5C5
		[CompilerGenerated]
		public static bool operator ==(GhostCopyPool.Copy left, GhostCopyPool.Copy right)
		{
			return left.Equals(right);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0002C3CF File Offset: 0x0002A5CF
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<GameObject>.Default.GetHashCode(this.<GameObject>k__BackingField) * -1521134295 + EqualityComparer<Renderer[]>.Default.GetHashCode(this.<Renderers>k__BackingField);
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0002C3F8 File Offset: 0x0002A5F8
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is GhostCopyPool.Copy && this.Equals((GhostCopyPool.Copy)obj);
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x0002C410 File Offset: 0x0002A610
		[CompilerGenerated]
		public bool Equals(GhostCopyPool.Copy other)
		{
			return EqualityComparer<GameObject>.Default.Equals(this.<GameObject>k__BackingField, other.<GameObject>k__BackingField) && EqualityComparer<Renderer[]>.Default.Equals(this.<Renderers>k__BackingField, other.<Renderers>k__BackingField);
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0002C442 File Offset: 0x0002A642
		[CompilerGenerated]
		public void Deconstruct(out GameObject GameObject, out Renderer[] Renderers)
		{
			GameObject = this.GameObject;
			Renderers = this.Renderers;
		}
	}
}
