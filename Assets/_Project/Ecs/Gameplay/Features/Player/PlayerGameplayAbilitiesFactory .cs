using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using Assets._Project.Ecs.Gameplay.Features.AI;
using Assets._Project.Ecs.Gameplay.Features.TeamsFeature;
using System;
using UnityEngine;

namespace Assets._Project.Ecs.Gameplay.Features.Player
{
    public class PlayerGameplayAbilitiesFactory : IDisposable
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly BrainsFactory _brainsFactory;
        private IDisposable _playerDisposable;

        private Teams _team;
        private ReactiveVariable<float> _attackDamage;
        private ReactiveVariable<float> _attackRadius;

        public PlayerGameplayAbilitiesFactory(EntitiesFactory entitiesFactory, BrainsFactory brainsFactory, PlayerHolderService playerHolderService)
        {
            _entitiesFactory = entitiesFactory;
            _brainsFactory = brainsFactory;

            _playerDisposable = playerHolderService.PlayerRegistred.Subscribe(InitializePlayer);
        }

        private void InitializePlayer(Entity player)
        {
            _team = player.Team.Value;
            _attackDamage = player.ExplotionDamage;
            _attackRadius = player.ExplotionRadius;
        }

        public void CreateAbilityBy(string abilityId,Vector3 position, out Entity entity)
        {
            switch (abilityId)
            {
                case "Bomb":
                    entity = CreateBobm(position);
                    break;

                case "DamageArea":
                    entity = CreateDamageArea(position);
                    break;

                case "Turret":
                    entity = CreateShootingTower(position);
                    break;

                case "None":
                    entity = null;
                    break;

                default:
                    throw new ArgumentException();
            }
        }

        public Entity CreateExplotionAttack (Vector3 position)
        {
           return _entitiesFactory.CreateExplotion(position,_team,_attackRadius.Value,_attackDamage.Value);
        }

        public Entity CreateBobm(Vector3 position)
        {
           return _entitiesFactory.CreateBomb(position, _team, _attackRadius.Value, 100f);
        }

        public Entity CreateShootingTower(Vector3 position)
        {
            Entity entity = _entitiesFactory.CreateRangeStayEntity(position,_team);
            _brainsFactory.CreateStayingRangeEntityBrain(entity);
            return entity;
        }

        public Entity CreateDamageArea(Vector3 position)
        {
            return _entitiesFactory.CreateDamageArea(position, 10f, _team);
        }

        public void Dispose()
        {
            _playerDisposable.Dispose();
        }
    }
}