using Assets._Project.Ecs.Gameplay.EntitiesCore;
namespace Assets._Project.Ecs.Gameplay.Features.Player
{
    public class PlayerFactory
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly PlayerUpgradesFactory _playerUpgradesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;

        public PlayerFactory(EntitiesFactory entitiesFactory, PlayerUpgradesFactory playerUpgradesFactory, EntitiesLifeContext entitiesLifeContext)
        {
            _entitiesFactory = entitiesFactory;
            _playerUpgradesFactory = playerUpgradesFactory;
            _entitiesLifeContext = entitiesLifeContext;
        }

        public Entity CreatePlayer()
        {
            Entity player = _entitiesFactory.CreatePlayer();

            _playerUpgradesFactory.CreatePassiveAbilitiesFor(player);

            _entitiesLifeContext.Add(player);

            return player;
        }
    }
}