using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WallsIn
{
    [Regeneration(RegenerationOption.Manual)]
    [Transaction(TransactionMode.Manual)]
    public class StartCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication app=commandData.Application;
            UIDocument uidoc = app.ActiveUIDocument;
            Document doc = uidoc.Document;

            //select room element
            Reference selectedRef = uidoc.Selection.PickObject(ObjectType.Element, new ElementTypeFilter<Room>());
            Room selectedRoom = doc.GetElement(selectedRef) as Room;


            //get all boundaries
            var options = new SpatialElementBoundaryOptions();
            var allLimits = selectedRoom.GetBoundarySegments(options).FirstOrDefault().Where(x=>x.ElementId != null);

            
            string finishWallTypeName = "Finish_30";

            //get type for finish walls
            var finishType = new FilteredElementCollector(doc)
                .OfClass(typeof(WallType))
                .FirstOrDefault(x => x.Name == finishWallTypeName ) as WallType;
            if (finishType==null)
            {
                return Result.Failed;
            }

          
            //create finish walls
            using (var tr = new Transaction(doc, "create finish"))
            {
                tr.Start();

                Plane plane = Plane.CreateByThreePoints(XYZ.Zero, XYZ.BasisX, XYZ.BasisY);
                SketchPlane sketchPlane = SketchPlane.Create(doc, plane);
                foreach (BoundarySegment segment in allLimits)
                {
                    Curve curve = segment.GetCurve();
                    Element limitEl = doc.GetElement(segment.ElementId);
                    if (limitEl.GetType() != typeof(Wall))
                    {
                        continue;
                    }
                  
                    Curve placeForFinish = GetPlaceForFinish(curve, selectedRoom, finishType.Width / 2);

                    Wall limitWall = doc.GetElement(segment.ElementId) as Wall;
                    double limitWallHeight = limitWall
                        .get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)
                        .AsDouble();

                   var finishWall=Wall.Create(
                        document: doc,
                        curve: placeForFinish,
                        wallTypeId: finishType.Id,
                        levelId: selectedRoom.LevelId,
                        height: limitWallHeight,
                        offset: 0,
                        flip: false,
                        structural: false);
                    //finishWall.get_Parameter(BuiltInParameter.WALL_KEY_REF_PARAM).Set(3);


         //join finish walls with boundaries

                    JoinGeometryUtils.JoinGeometry(doc, finishWall, limitWall);

                }
                tr.Commit();
            }

          

            return Result.Succeeded;
        }

        //смещение линии вставки отделки
        private Curve GetPlaceForFinish(Curve curve, Room room, double offset)
        {
            var rotatedCurve = curve.CreateTransformed(Transform.CreateRotation(XYZ.BasisZ, Math.PI / 2));

            var point1 = rotatedCurve.GetEndPoint(0);
            var point2 = rotatedCurve.GetEndPoint(1);

            XYZ vectorOffset = null;

            if (room.IsPointInRoom(point1))
            {
                vectorOffset = (point1 - point2).Normalize();
            }
            else
            {
                vectorOffset = (point2 - point1).Normalize();
            }

            var placeForFinish = CreateOffset(curve, vectorOffset, offset);

            return placeForFinish;
        }

        private Curve CreateOffset(Curve curve, XYZ vector, double distance)
        {
            if (curve is Line line)
            {
                var point1 = curve.GetEndPoint(0);
                var point2 = curve.GetEndPoint(1);

                point1 = point1 + vector * distance;
                point2 = point2 + vector * distance;

                return Line.CreateBound(point1, point2) ;
            }

            return curve;
        }
    }
    // не дает выбирать что-то кроме помещений
    internal class ElementTypeFilter<T> : ISelectionFilter
    {
        public bool AllowElement(Element elem)
        {
            return elem is T;
        }

        public bool AllowReference(Reference reference, XYZ position)
        {
            return false;
        }
    }
}
