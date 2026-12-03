using Assets._Project.Develop.Runtime.Utilities;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Ecs.Gameplay.EntitiesCore;
using Assets._Project.Ecs.Gameplay.EntitiesCore.Systems;
using Assets._Project.Ecs.Gameplay.Features.AplyDamage;
using System;
using System.Collections.Generic;

namespace Assets._Project.Ecs.Gameplay.Features.ContactTakeDamage
{
    public class DealDamageOnContactSystem : IInitializableSystem, IUpdatableSystem, IDisposableSystem
    {
        private Entity _entity;
        private Buffer<Entity> _contacts;
        private ReactiveVariable<float> _damage;
        private IDisposable _eventDisposable;

        private List<Entity> _processedEntities;

        public void OnInit(Entity entity)
        {
            _contacts = entity.ContactEntitiesBuffer;
            _damage = entity.BodyContactDamage;
            _entity = entity;

            if( entity.TryGetClearProcessedEntitiesEvent(out ReactiveEvent clearEvent))
                _eventDisposable = clearEvent.Subscribe(ClearProcessedEntities);

            _processedEntities = new List<Entity>(_contacts.Items.Length);
        }

        public void OnUpdate(float deltaTime)
        {
            for (int i = 0; i < _contacts.Count; i++)
            {
                Entity contactEntity = _contacts.Items[i];

                if (_processedEntities.Contains(contactEntity) == false)
                {
                    _processedEntities.Add(contactEntity);

                    if (contactEntity.HasComponent<TakeDamageRequest>())
                        EntitiesHelper.TryTakeDamageFrom(_entity, contactEntity, _damage.Value);
                }
            }

            for (int i = _processedEntities.Count-1 ; i >= 0; i--)
                if(ContainInContacts(_processedEntities[i]) == false)
                    _processedEntities.RemoveAt(i);

        }

        public bool ContainInContacts(Entity entity)
        {
            for (int i = 0; i < _contacts.Count; i++)
                if (_contacts.Items[i] == entity)
                    return true;

                return false;
        }

        private void ClearProcessedEntities() => _processedEntities.Clear();

        public void OnDispose()
        {
            _eventDisposable?.Dispose();
        }
    }
}