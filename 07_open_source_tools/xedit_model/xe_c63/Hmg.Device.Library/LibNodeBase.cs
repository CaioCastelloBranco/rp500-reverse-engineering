using System;
using System.IO;

namespace Hmg.Device.Library;

public abstract class LibNodeBase : IDisposable
{
	private LibNodeCollection nodes;

	private LibNodeCollection parentCollection;

	private string name;

	public LibNodeCollection Nodes => nodes;

	public LibNodeBase Parent
	{
		get
		{
			if (parentCollection != null)
			{
				return parentCollection.OwnerNode;
			}
			return null;
		}
	}

	public virtual ILibrary Root
	{
		get
		{
			if (parentCollection != null)
			{
				return parentCollection.OwnerNode.Root;
			}
			return null;
		}
	}

	public LibNodeCollection RootNodes
	{
		get
		{
			LibNodeBase libNodeBase = this;
			while (libNodeBase.Parent != null)
			{
				libNodeBase = libNodeBase.Parent;
			}
			return libNodeBase.parentCollection;
		}
	}

	internal LibNodeCollection ParentCollection
	{
		set
		{
			parentCollection = value;
			OnNodeInTree();
		}
	}

	public int Index => parentCollection.IndexOf(this);

	public virtual string Text => Name;

	public virtual string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				name = value;
				OnNameChanged();
			}
		}
	}

	public abstract NodeType NodeType { get; }

	public virtual int MaxNameLength => 64;

	public virtual bool CanEditText => false;

	public virtual bool CanOpenForEditing => false;

	public virtual bool Writable => true;

	public virtual string DataFormatName => string.Empty;

	public virtual bool IsDynamicallyPopulated => false;

	public event EventHandler NodeNameChanged;

	public event EventHandler Selecting;

	public event EventHandler Opening;

	public LibNodeBase()
	{
		nodes = new LibNodeCollection(this);
	}

	public LibNodeBase(string name)
	{
		nodes = new LibNodeCollection(this);
		this.name = name;
	}

	public virtual object GetNodeData()
	{
		throw new NotImplementedException();
	}

	public virtual void SetNodeData(object data)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnNodeInTree()
	{
	}

	public void Remove()
	{
		if (parentCollection == null)
		{
			throw new InvalidOperationException("Model node is not in a collection");
		}
		parentCollection.Remove(this);
	}

	protected virtual void OnNameChanged()
	{
		if (this.NodeNameChanged != null)
		{
			this.NodeNameChanged(this, EventArgs.Empty);
		}
	}

	public virtual TargetNodeOps GetTargetNodeOps(LibNodeBase sourceNode)
	{
		return TargetNodeOps.None;
	}

	public virtual SourceNodeOps GetSourceNodeOps()
	{
		return SourceNodeOps.None;
	}

	protected LibNodeBase FindDescendant(string path)
	{
		int num = path.IndexOf(Path.DirectorySeparatorChar);
		string topLevelName;
		if (num > 0)
		{
			topLevelName = path.Substring(0, num);
		}
		else
		{
			topLevelName = path;
		}
		Predicate<LibNodeBase> match = (LibNodeBase node) => node.Name == topLevelName;
		LibNodeBase libNodeBase = Nodes.Find(match);
		if (libNodeBase != null)
		{
			string empty = string.Empty;
			if (num < path.Length - 1)
			{
				empty = path.Substring(num + 1);
				return libNodeBase.FindDescendant(empty);
			}
			return this;
		}
		return null;
	}

	public virtual void Select()
	{
		if (this.Selecting != null)
		{
			this.Selecting(this, EventArgs.Empty);
		}
	}

	public virtual void Open()
	{
		if (this.Opening != null)
		{
			this.Opening(this, EventArgs.Empty);
		}
	}

	public virtual void EnsurePopulated()
	{
	}

	protected internal void OnDescendentNodeSelectedInternal(LibNodeBase node)
	{
		if (Parent != null)
		{
			Parent.OnDescendentNodeSelectedInternal(node);
		}
		OnDescendentNodeSelected(node);
	}

	protected virtual void OnDescendentNodeSelected(LibNodeBase node)
	{
	}

	public override string ToString()
	{
		return Text;
	}

	public virtual void CopyFrom(LibNodeBase node)
	{
		if (!GetType().IsInstanceOfType(node))
		{
			throw new InvalidOperationException("Source node must be of the same Type");
		}
		Name = node.Name;
		foreach (LibNodeBase node3 in node.nodes)
		{
			LibNodeBase node2 = (LibNodeBase)Activator.CreateInstance(node3.GetType());
			nodes.Add(node2);
		}
	}

	public void Dispose()
	{
		nodes.Clear();
		if (parentCollection != null)
		{
			parentCollection.Remove(this);
		}
	}
}
