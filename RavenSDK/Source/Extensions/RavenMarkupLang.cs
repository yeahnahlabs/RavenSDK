using System.Collections.Generic;
using System.Numerics;
using RavenSDK;
using RavenSDK.Debug;
using System.Reflection;

namespace RavenSDK.RML;

public static class RavenMarkupLang
{
    /// <summary>
    /// Gets the type of the value given
    /// </summary>
    /// <param name="input">The value as a string</param>
    /// <returns>The type of value it is</returns>
    public static System.Type GetValueType(string input)
    {
        if (int.TryParse(input, out int i))
            return typeof(int);

        if (float.TryParse(input, out float f))
            return typeof(float);

        if (input.StartsWith("vec2("))
            return typeof(System.Numerics.Vector2);

        if (input.StartsWith("vec3("))
            return typeof(System.Numerics.Vector3);
    
        if(input.StartsWith("vec4("))
            return typeof(System.Numerics.Vector4);

        if (input.StartsWith("id("))
            return typeof(string);

        if(input == "true" || input == "false")
            return typeof(bool);

        return typeof(string);
    }

    public static object ParseValue(string input)
    {
        if (int.TryParse(input, out int i))
            return i;

        if (float.TryParse(input, out float f))
            return f;

        if (MathExtensions.ParseVec2(input, out Vector2 v2))
            return v2;

        if (MathExtensions.ParseVec3(input, out Vector3 v3))
            return v3;

        if (MathExtensions.ParseVec4(input, out Vector4 v4))
            return v4;

        if (input == "true")
            return true;
        else if (input == "false")
            return false;


        return input;
    }

    public static string BuildRMLProperty(string label, object value)
    {
        if (value is int i)
            return $"{label}:{i.ToString()}";

        if (value is float f)
            return $"{label}:{f.ToString()}";

        if (value is Vector2 v2)
            return $"{label}:vec2({v2.X}, {v2.Y})";

        if (value is Vector3 v3)
            return $"{label}:{v3.X}, {v3.Y}, {v3.Z}";
        
        if(value is Vector4 v4)
            return $"{label}:{v4.X}, {v4.Y}, {v4.Z}, {v4.W}";

        if (value is GameObject go)
            return $"{label}:id({go.ObjectId})";

        if (value is bool b)
        {
            if (b)
                return $"{label}:true";
            
            return $"{label}:false";
        }

        return $"{label}:{value.ToString()}";
    }
    
    
    public static void LevelObjectParms(string input, out string paramName, object? paramValue)
    {
        paramName = "";
        string[] splitParam = input.Split(':');
        if (splitParam.Length != 2)
        {
            paramName = splitParam[0];
            if (string.IsNullOrEmpty(paramName))
            {
                Logger.Log(nameof(RavenMarkupLang), "Parameter received is empty", Logger.LogTypeEnum.Error);
                paramValue = null;
                return;
            }

            paramValue = ParseValue(splitParam[1]);
            return;
        }
    }
}
