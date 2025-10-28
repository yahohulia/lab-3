using System;
using System.Collections.Generic;
using System.Linq;
using EntityContext; 
using Entity;       

namespace EntityService
{
    public class CircleService
    {
        private readonly EntityContext<Circle> _context;

        public CircleService(EntityContext<Circle> context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        private CircleModel MapToModel(Circle entity)
        {
            return new CircleModel
            {
                Id = entity.Id,
                FillColor = entity.FillColor,
                BorderColor = entity.BorderColor,
                Radius = entity.Radius
            };
        }

        private Circle MapToEntity(CircleModel model)
        {
            var entity = new Circle(
                model.FillColor,
                model.BorderColor,
                model.Radius
            );
            if (model.Id != Guid.Empty)
            {
                entity.Id = model.Id;
            }
            return entity;
        }

        public IEnumerable<CircleModel> GetAllCircles()
        {
            return _context.GetAll().Select(MapToModel);
        }

        public void AddNewCircle(CircleModel newCircle)
        {
            if (newCircle == null)
                throw new CircleServiceException("Circle data cannot be 'null'");
            if (string.IsNullOrWhiteSpace(newCircle.FillColor))
                throw new CircleServiceException("Fill color cannot be empty.");
            if (string.IsNullOrWhiteSpace(newCircle.BorderColor))
                throw new CircleServiceException("Border color cannot be empty.");
            if (newCircle.Radius <= 0)
                throw new CircleServiceException("Radius must be positive.");

            var circleEntity = MapToEntity(newCircle);
            _context.Add(circleEntity);
        }

        public void ScaleCircle(Guid circleId, double scaleFactor)
        {
            if (scaleFactor <= 0)
            {
                throw new CircleServiceException("Scale factor must be positive.");
            }

            var circleEntity = _context.GetById(circleId, circle => circle.Id);
            if (circleEntity == null)
            {
                throw new CircleServiceException("Circle with this ID not found.");
            }

            circleEntity.ScaleRadius(scaleFactor);
        }

        public void RemoveCircle(Guid circleId)
        {
            var circleEntity = _context.GetById(circleId, circle => circle.Id);
            if (circleEntity == null)
            {
                throw new CircleServiceException("Circle with this ID not found.");
            }

            _context.Remove(circleEntity);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}