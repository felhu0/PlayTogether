using Domain.Aggregates.Players;
using Infrastructure.Persistence.EFC.Entities;

namespace Infrastructure.Persistence.EFC.Factories
{
    //Mapper från Domain Model → Entity.
    public static class PlayerEntityFactory
    {
        public static PlayerEntity Create() => new();
        public static PlayerEntity Create(Player model)
        {
            var date = DateTime.UtcNow;

            var entity = new PlayerEntity()
            {
                Id = model.Id,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                CreatedAt = date,
                ModifiedAt = date,
            };

            return entity;
        }
    }
}
