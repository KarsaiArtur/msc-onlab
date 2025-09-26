using UnityEngine;

public class Utilities
{
  public class TransformCopy {
    public Vector3 localPosition;
    public Quaternion localRotation;
    public Vector3 localScale;
  }

  static public void ResetTransform(Transform transform, Transform changeTo)
  {
    transform.transform.localScale = changeTo.localScale;
    transform.transform.localRotation = changeTo.localRotation;
    transform.transform.localPosition = changeTo.localPosition;
  }

  static public void ResetTransformFromCopy(Transform transform, TransformCopy changeTo)
  {
    transform.transform.localScale = changeTo.localScale;
    transform.transform.localRotation = changeTo.localRotation;
    transform.transform.localPosition = changeTo.localPosition;
  }
  
  static public TransformCopy CopyTransform(Transform input)
  {
    var copy = new TransformCopy();
    copy.localScale = input.localScale;
    copy.localRotation = input.localRotation;
    copy.localPosition = input.localPosition;
    return copy;
  }
}
