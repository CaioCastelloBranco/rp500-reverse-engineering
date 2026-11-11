using System;
using System.Collections;

namespace Hmg.Device.Library;

public class LibNodeCollection : CollectionBase
{
	private LibNodeBase ownerNode;

	private EventHandler nodeSelected;

	public LibNodeBase OwnerNode => ownerNode;

	public LibNodeBase this[int index] => (LibNodeBase)base.List[index];

	public event EventHandler<LibNodeEventArgs> NodeAdded;

	public event EventHandler<LibNodeEventArgs> NodeRemoved;

	public event EventHandler<LibNodeSetEventArgs> NodeSet;

	public event EventHandler<LibNodeMoveEventArgs> NodeMoved;

	public LibNodeCollection()
		: this(null)
	{
	}

	public LibNodeCollection(LibNodeBase owner)
	{
		ownerNode = owner;
		nodeSelected = ChildNodeSelected;
	}

	public void ReplaceAt(int index, LibNodeBase newNode)
	{
		LibNodeBase libNodeBase = this[index];
		libNodeBase.ParentCollection = null;
		libNodeBase.Selecting -= nodeSelected;
		newNode.ParentCollection = this;
		base.List[index] = newNode;
		newNode.Selecting += nodeSelected;
	}

	public virtual int Add(LibNodeBase node)
	{
		int num = base.List.Add(node);
		node.ParentCollection = this;
		node.Selecting += nodeSelected;
		if (this.NodeAdded != null)
		{
			this.NodeAdded(this, new LibNodeEventArgs(node, num));
		}
		return num;
	}

	public virtual void Insert(int index, LibNodeBase node)
	{
		node.ParentCollection = this;
		node.Selecting += nodeSelected;
		base.List.Insert(index, node);
		if (this.NodeAdded != null)
		{
			this.NodeAdded(this, new LibNodeEventArgs(node, index));
		}
	}

	protected override void OnSetComplete(int index, object oldValue, object newValue)
	{
		base.OnSetComplete(index, oldValue, newValue);
		if (this.NodeSet != null)
		{
			this.NodeSet(this, new LibNodeSetEventArgs((LibNodeBase)oldValue, (LibNodeBase)newValue, index));
		}
	}

	protected override void OnClear()
	{
		for (int num = base.Count - 1; num >= 0; num--)
		{
			((LibNodeBase)base.List[num]).Dispose();
		}
		base.OnClear();
	}

	public virtual void Remove(LibNodeBase node)
	{
		int index = IndexOf(node);
		node.Selecting -= nodeSelected;
		base.List.Remove(node);
		node.ParentCollection = null;
		if (this.NodeRemoved != null)
		{
			this.NodeRemoved(this, new LibNodeEventArgs(node, index));
		}
	}

	public bool Contains(LibNodeBase node)
	{
		return base.List.Contains(node);
	}

	public int IndexOf(LibNodeBase node)
	{
		return base.List.IndexOf(node);
	}

	public LibNodeBase Find(Predicate<LibNodeBase> match)
	{
		if (match == null)
		{
			throw new ArgumentNullException("match");
		}
		for (int i = 0; i < base.List.Count; i++)
		{
			LibNodeBase libNodeBase = (LibNodeBase)base.List[i];
			if (match(libNodeBase))
			{
				return libNodeBase;
			}
		}
		return null;
	}

	public void Move(LibNodeBase node, int newIndex)
	{
		int index = node.Index;
		base.InnerList.Remove(node);
		if (newIndex > index)
		{
			newIndex--;
		}
		base.InnerList.Insert(newIndex, node);
		if (this.NodeMoved != null)
		{
			this.NodeMoved(this, new LibNodeMoveEventArgs(node, index, newIndex));
		}
	}

	private void ChildNodeSelected(object sender, EventArgs e)
	{
		if (ownerNode != null)
		{
			ownerNode.OnDescendentNodeSelectedInternal((LibNodeBase)sender);
		}
	}

	public string[] GetNodeNames()
	{
		string[] array = new string[base.Count];
		for (int i = 0; i < base.Count; i++)
		{
			array[i] = this[i].Name;
		}
		return array;
	}
}
