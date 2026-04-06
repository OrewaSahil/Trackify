package crc64642f8023aa683dcb;


public class LRUCache
	extends android.util.LruCache
	implements
		mono.android.IGCUserPeer
{

	public LRUCache (int p0)
	{
		super (p0);
		if (getClass () == LRUCache.class) {
			mono.android.TypeManager.Activate ("FFImageLoading.Cache.LRUCache, FFImageLoading.Maui", "System.Int32, System.Private.CoreLib", this, new java.lang.Object[] { p0 });
		}
	}

	public int sizeOf (java.lang.Object p0, java.lang.Object p1)
	{
		return n_sizeOf (p0, p1);
	}

	private native int n_sizeOf (java.lang.Object p0, java.lang.Object p1);

	public void entryRemoved (boolean p0, java.lang.Object p1, java.lang.Object p2, java.lang.Object p3)
	{
		n_entryRemoved (p0, p1, p2, p3);
	}

	private native void n_entryRemoved (boolean p0, java.lang.Object p1, java.lang.Object p2, java.lang.Object p3);

	private java.util.ArrayList refList;
	public void monodroidAddReference (java.lang.Object obj)
	{
		if (refList == null)
			refList = new java.util.ArrayList ();
		refList.add (obj);
	}

	public void monodroidClearReferences ()
	{
		if (refList != null)
			refList.clear ();
	}
}
