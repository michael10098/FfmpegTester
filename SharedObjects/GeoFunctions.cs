using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharedObjects;
using QVDatabase;

namespace SharedObjects
{
    public class GeoFunctions
    {
        /* This function is not used.  It is included here for reference only.
         * This function takes into account the earth's curvature.  The function
         * DistanceBetweenPointsInFeetFast is used instead because it is faster.
         * However, it is not as accurate.
        /// <summary>
        /// Calculates the distance between two points on earth.
        /// This formula is described here http://www.meridianworlddata.com/Distance-Calculation.asp.
        /// </summary>
        /// <param name="latlng1"></param>
        /// <param name="latlng2"></param>
        /// <returns></returns>
        public double DistanceBetweenPointsInFeet(LatLng latlng1, LatLng latlng2)
        {
            // convert everything to radians
            double A = latlng1.Latitude * Math.PI / 180;
            double B = latlng1.Longitude * Math.PI / 180;
            double C = latlng2.Latitude * Math.PI / 180;
            double D = latlng2.Longitude * Math.PI / 180;

            // 3963.0 statute miles is the radius of earth.
            // 5280 is the number of feet in a statute mile
            const double R = 3963.0 * 5280;

            // see if the points are equal
            if (A == C && B == D)
            {
                // the points are equal so return 0
                return 0;
            }
            else
            {
                return R * Math.Acos(Math.Sin(A) * Math.Sin(C) + Math.Cos(D - B) * Math.Cos(A) * Math.Cos(C));
            }
        }
         */

        /// <summary>
        /// Calculates the distance between two points on earth using a fast formula that can have as
        /// much as 10% error.
        /// This formula is described here http://www.meridianworlddata.com/Distance-Calculation.asp.
        /// </summary>
        /// <param name="latlng1"></param>
        /// <param name="latlng2"></param>
        /// <returns></returns>
        static public double DistanceBetweenPointsInFeetFast(LatLng latlng1, LatLng latlng2)
        {
            // calculate X and Y
            double X = (latlng2.Latitude - latlng1.Latitude) * 69.1;
            double Y = (latlng2.Longitude - latlng1.Longitude) * 53.0;

            return Math.Sqrt(X * X + Y * Y) * 5280;
        }

        /// <summary>
        /// Given an array of points, return the center of the polygon that defines the points
        /// </summary>
        /// <param name="latLngPoints"></param>
        /// <returns></returns>
        static public LatLng CenterOfPolygon(LatLng[] latLngPoints)
        {
            double latitudeSum = 0;
            double longitudeSum = 0;
            int numberOfPoints = latLngPoints.Length;

            foreach (LatLng point in latLngPoints)
            {
                latitudeSum += point.Latitude;
                longitudeSum += point.Longitude;
            }
            return new LatLng(
                latitudeSum / numberOfPoints,
                longitudeSum / numberOfPoints);
        }

        static public bool PolygonContainsPoint(LatLng point, LatLng[] polygon)
        {
            // the polygon array must have at least one point
            if(polygon.Length == 0)
                return false;

            // find the bounding rectangle of all the points in the polygon
            LatLng upperLeftBoundingRectangle = new LatLng(polygon[0].Latitude, polygon[0].Longitude);
            LatLng lowerRightBoundingRectangle = new LatLng(polygon[0].Latitude, polygon[0].Longitude);
            foreach (LatLng polygonPoint in polygon)
            {
                if (polygonPoint.Latitude > upperLeftBoundingRectangle.Latitude)
                    upperLeftBoundingRectangle.Latitude = polygonPoint.Latitude;
                if (polygonPoint.Latitude < lowerRightBoundingRectangle.Latitude)
                    lowerRightBoundingRectangle.Latitude = polygonPoint.Latitude;
                if (polygonPoint.Longitude < upperLeftBoundingRectangle.Longitude)
                    upperLeftBoundingRectangle.Longitude = polygonPoint.Longitude;
                if (polygonPoint.Longitude > lowerRightBoundingRectangle.Longitude)
                    lowerRightBoundingRectangle.Longitude = polygonPoint.Longitude;
            }
            if (
                point.Latitude > upperLeftBoundingRectangle.Latitude ||
                point.Latitude < lowerRightBoundingRectangle.Latitude ||
                point.Longitude < upperLeftBoundingRectangle.Longitude ||
                point.Longitude > lowerRightBoundingRectangle.Longitude)
            {
                // the latLng point is outside of the bounding rectangle
                return false;
            }

            // see if the point is inside the polygon
            int numPoints = polygon.Length;
            bool inPoly = false;
            int i;
            int j = numPoints - 1;
            for (i = 0; i < numPoints; i++)
            {
                LatLng vertex1 = polygon[i];
                LatLng vertex2 = polygon[j];

                if (
                    vertex1.Longitude < point.Longitude &&
                    vertex2.Longitude >= point.Longitude ||
                    vertex2.Longitude < point.Longitude &&
                    vertex1.Longitude >= point.Longitude)
                {
                    if (
                        vertex1.Latitude + (point.Longitude - vertex1.Longitude) /
                        (vertex2.Longitude - vertex1.Longitude) * (vertex2.Latitude - vertex1.Latitude) < point.Latitude)
                    {
                        inPoly = !inPoly;
                    }
                }
                j = i;
            }

            return inPoly;
        }
    }
}
