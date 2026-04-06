package crc643d7034af174d7324;


public class FFBitmapDrawable
	extends crc643d7034af174d7324.SelfDisposingBitmapDrawable
	implements
		mono.android.IGCUserPeer
{

	public FFBitmapDrawable ()
	{
		super ();
		if (getClass () == FFBitmapDrawable.class) {
			mono.android.TypeManager.Activate ("FFImageLoading.Drawables.FFBitmapDrawable, FFImageLoading.Maui", "", this, new java.lang.Object[] {  });
		}
	}

	public FFBitmapDrawable (android.content.res.Resources p0, android.graphics.Bitmap p1)
	{
		super (p0, p1);
		if (getClass () == FFBitmapDrawable.class) {
			mono.android.TypeManager.Activate ("FFImageLoading.Drawables.FFBitmapDrawable, FFImageLoading.Maui", "Android.Content.Res.Resources, Mono.Android:Android.Graphics.Bitmap, Mono.Android", this, new java.lang.Object[] { p0, p1 });
		}
	}

	public FFBitmapDrawable (android.content.res.Resources p0, java.io.InputStream p1)
	{
		super (p0, p1);
		if (getClass () == FFBitmapDrawable.class) {
			mono.android.TypeManager.Activate ("FFImageLoading.Drawables.FFBitmapDrawable, FFImageLoading.Maui", "Android.Content.Res.Resources, Mono.Android:System.IO.Stream, System.Private.CoreLib", this, new java.lang.Object[] { p0, p1 });
		}
	}

	public FFBitmapDrawable (android.content.res.Resources p0, java.lang.String p1)
	{
		super (p0, p1);
		if (getClass () == FFBitmapDrawable.class) {
			mono.android.TypeManager.Activate ("FFImageLoading.Drawables.FFBitmapDrawable, FFImageLoading.Maui", "Android.Content.Res.Resources, Mono.Android:System.String, System.Private.CoreLib", this, new java.lang.Object[] { p0, p1 });
		}
	}

	public FFBitmapDrawable (android.content.res.Resources p0)
	{
		super (p0);
		if (getClass () == FFBitmapDrawable.class) {
			mono.android.TypeManager.Activate ("FFImageLoading.Drawables.FFBitmapDrawable, FFImageLoading.Maui", "Android.Content.Res.Resources, Mono.Android", this, new java.lang.Object[] { p0 });
		}
	}

	public FFBitmapDrawable (android.graphics.Bitmap p0)
	{
		super (p0);
		if (getClass () == FFBitmapDrawable.class) {
			mono.android.TypeManager.Activate ("FFImageLoading.Drawables.FFBitmapDrawable, FFImageLoading.Maui", "Android.Graphics.Bitmap, Mono.Android", this, new java.lang.Object[] { p0 });
		}
	}

	public void onBoundsChange (android.graphics.Rect p0)
	{
		n_onBoundsChange (p0);
	}

	private native void n_onBoundsChange (android.graphics.Rect p0);

	public void draw (android.graphics.Canvas p0)
	{
		n_draw (p0);
	}

	private native void n_draw (android.graphics.Canvas p0);

	public void setAlpha (int p0)
	{
		n_setAlpha (p0);
	}

	private native void n_setAlpha (int p0);

	public void setColorFilter (int p0, android.graphics.PorterDuff.Mode p1)
	{
		n_setColorFilter (p0, p1);
	}

	private native void n_setColorFilter (int p0, android.graphics.PorterDuff.Mode p1);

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
