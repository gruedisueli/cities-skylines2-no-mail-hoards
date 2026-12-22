using Game;
using Game.Economy;
using Game.Prefabs;
using Unity.Collections;
using Unity.Entities;

namespace no_mail_hoards
{
    /// <summary>
    /// Removes mail storage from all non-postal storage facility prefabs.
    /// </summary>
    /// <remarks>
    /// Storage facilities that hold local, unsorted or outgoing mail break the game's mail distribution.
    /// The game does not offer a setting for this, and duplicating assets to remove the mail storage is
    /// unsustainable, so this system clears the mail bits from <see cref="StorageCompanyData.m_StoredResources"/>
    /// and <see cref="StorageAreaData.m_Resources"/> on the in-memory prefab entities every time the game loads.
    /// Storage areas are the storage path used by building upgrades, so both components are patched.
    /// It never writes to the prefab files on disk, so uninstalling the mod leaves the game installation
    /// untouched and the prefabs revert to their defaults.
    /// </remarks>
    public partial class StripMailStorageSystem : GameSystemBase
    {
        /// <summary>
        /// Bit mask of the mail resources that must not be stored by non-postal storage facilities.
        /// </summary>
        private const Resource MailResources =
            Resource.UnsortedMail | Resource.LocalMail | Resource.OutgoingMail;

        private EntityQuery m_StorageCompanyQuery;
        private EntityQuery m_StorageAreaQuery;
        private PrefabSystem m_PrefabSystem;

        protected override void OnCreate()
        {
            base.OnCreate();

            m_PrefabSystem = World.GetOrCreateSystemManaged<PrefabSystem>();

            // Storage companies carry StorageCompanyData; postal facilities carry PostFacilityData and must keep mail.
            m_StorageCompanyQuery = GetEntityQuery(
                ComponentType.ReadWrite<StorageCompanyData>(),
                ComponentType.Exclude<PostFacilityData>());

            // Storage areas (used by building upgrades) carry StorageAreaData; postal facilities are excluded here too.
            m_StorageAreaQuery = GetEntityQuery(
                ComponentType.ReadWrite<StorageAreaData>(),
                ComponentType.Exclude<PostFacilityData>());
        }

        protected override void OnUpdate()
        {
            int patchedCount = StripStorageCompanies();
            patchedCount += StripStorageAreas();

            if (patchedCount > 0)
                Mod.log.Info($"Removed mail storage from {patchedCount} storage prefab(s).");
        }

        private int StripStorageCompanies()
        {
            using NativeArray<Entity> entities = m_StorageCompanyQuery.ToEntityArray(Allocator.Temp);
            int patchedCount = 0;

            for (int i = 0; i < entities.Length; i++)
            {
                Entity entity = entities[i];
                StorageCompanyData data = EntityManager.GetComponentData<StorageCompanyData>(entity);

                // Nothing to do when the prefab does not declare any mail storage.
                if ((data.m_StoredResources & MailResources) == 0)
                    continue;

                data.m_StoredResources &= ~MailResources;
                EntityManager.SetComponentData(entity, data);
                patchedCount++;

                Mod.log.Info($"Removed mail storage from prefab '{m_PrefabSystem.GetPrefabName(entity)}'.");
            }

            return patchedCount;
        }

        private int StripStorageAreas()
        {
            using NativeArray<Entity> entities = m_StorageAreaQuery.ToEntityArray(Allocator.Temp);
            int patchedCount = 0;

            for (int i = 0; i < entities.Length; i++)
            {
                Entity entity = entities[i];
                StorageAreaData data = EntityManager.GetComponentData<StorageAreaData>(entity);

                // Nothing to do when the storage area does not declare any mail storage.
                if ((data.m_Resources & MailResources) == 0)
                    continue;

                data.m_Resources &= ~MailResources;
                EntityManager.SetComponentData(entity, data);
                patchedCount++;

                Mod.log.Info($"Removed mail storage from upgrade prefab '{m_PrefabSystem.GetPrefabName(entity)}'.");
            }

            return patchedCount;
        }
    }
}
