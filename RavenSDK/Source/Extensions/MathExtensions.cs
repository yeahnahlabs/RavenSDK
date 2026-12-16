using System.Collections.Generic;
using System.Numerics;


namespace RavenSDK;

public static class MathExtensions
{
    public static Vector2 ToVec2(this Vector3 target)
        => new Vector2(target.X, target.Y);
    public static Vector3 ToVec3(this Vector2 target)
        => new Vector3(target.X, target.Y, 0f);

    public static string ToRmlValue(this Vector2 target)
        => $"vec2({target.X}, {target.Y})";
    public static string ToRmlValue(this Vector3 target)
        => $"vec3({target.X}, {target.Y}, {target.Z})";
    public static string ToRmlValue(this Vector4 target)
        => $"vec4({target.X}, {target.Y}, {target.Z}, {target.W})";
    

    public static bool ParseVec2(string input, out Vector2 result)
    {
        result = Vector2.Zero;
        if (!input.StartsWith("vec2("))
            return false;

        string strValue = input.Replace("vec2()", "");
        string[] floatValueSplit = strValue.Split(",");
        if (floatValueSplit.Length != 2)
            return false;
        
        
        if (float.TryParse(floatValueSplit[0], out float x) && float.TryParse(floatValueSplit[1], out float y))
        {
            result = new Vector2(x, y);
            return true;
        }


        return false;
    }


    public static bool ParseVec3(string input, out Vector3 result)
    {
        result = Vector3.Zero;
        if (!input.StartsWith("vec3("))
            return false;


        string strValue = input.Replace("vec3()", "");
        string[] floatValueSplit = strValue.Split(",");
        if (floatValueSplit.Length != 3)
            return false;
        
        
        if (float.TryParse(floatValueSplit[0], out float x)
            && float.TryParse(floatValueSplit[1], out float y)
            && float.TryParse(floatValueSplit[2], out float z))
        {
            result = new Vector3(x, y, z);
            return true;
        }


        return false;
    }

    public static bool ParseVec4(string input, out Vector4 result)
    {
        result = Vector4.Zero;
        if (!input.StartsWith("vec4("))
            return false;

        string strValue = input.Replace("vec4()", "");
        string[] floatValueSplit = strValue.Split(",");
        if (floatValueSplit.Length != 4)
            return false;
        
        if (float.TryParse(floatValueSplit[0], out float x)
            && float.TryParse(floatValueSplit[1], out float y)
            && float.TryParse(floatValueSplit[2], out float z)
            && float.TryParse(floatValueSplit[3], out float w))
        {
            result = new Vector4(x, y, z, w);
            return true;
        }


        return false;
    }
    
}