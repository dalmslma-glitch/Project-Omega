using UnityEngine;

public class GeoCoordinateProjector : MonoBehaviour
{
    [Header("Geographic origin")]
    public double originLatitude = 33.5138;
    public double originLongitude = 36.2765;

    [Header("Unity mapping")]
    [Min(0.01f)] public float metersToUnityUnits = 0.01f;
    public Vector3 worldOrigin;

    private const double EarthRadiusMeters = 6378137.0;

    public Vector3 ToWorld(double latitude, double longitude, float elevationMeters = 0f)
    {
        double lat0 = originLatitude * Mathf.Deg2Rad;
        double deltaLat = (latitude - originLatitude) * Mathf.Deg2Rad;
        double deltaLon = (longitude - originLongitude) * Mathf.Deg2Rad;

        double eastMeters = EarthRadiusMeters * deltaLon * System.Math.Cos(lat0);
        double northMeters = EarthRadiusMeters * deltaLat;

        return worldOrigin + new Vector3(
            (float)eastMeters * metersToUnityUnits,
            elevationMeters * metersToUnityUnits,
            (float)northMeters * metersToUnityUnits);
    }

    public Vector2 ToLatitudeLongitude(Vector3 worldPosition)
    {
        Vector3 local = (worldPosition - worldOrigin) / metersToUnityUnits;
        double latitude = originLatitude + (local.z / EarthRadiusMeters) * Mathf.Rad2Deg;
        double longitude = originLongitude +
            (local.x / (EarthRadiusMeters * System.Math.Cos(originLatitude * Mathf.Deg2Rad))) * Mathf.Rad2Deg;
        return new Vector2((float)latitude, (float)longitude);
    }
}
