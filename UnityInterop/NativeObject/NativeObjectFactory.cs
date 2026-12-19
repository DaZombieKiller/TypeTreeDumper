namespace Unity
{
    public unsafe class NativeObjectFactory
    {
        readonly UnityVersion version;
        readonly SymbolResolver resolver;

        readonly MemLabelId* kMemBaseObject;

        readonly delegate* unmanaged[Cdecl]<void*> s_GetSpriteAtlasDatabase;

        readonly delegate* unmanaged[Cdecl]<void*> s_GetSceneVisibilityState;

        readonly delegate* unmanaged[Cdecl]<void*> s_GetInspectorExpandedState;

        readonly delegate* unmanaged[Cdecl]<void*> s_GetAnnotationManager;

        readonly delegate* unmanaged[Cdecl]<void*> s_GetMonoManager;

        readonly delegate* unmanaged[Cdecl]<void*> s_GetTimeManager;

        readonly delegate* unmanaged[Cdecl]<int, int, void*, ObjectCreationMode, void*> s_ProduceV3_4;

        readonly delegate* unmanaged[Cdecl]<int, int, MemLabelId, ObjectCreationMode, void*> s_ProduceV3_5__32;

        readonly delegate* unmanaged[Cdecl]<int, int, MemLabelId*, ObjectCreationMode, void*> s_ProduceV3_5__64;

        readonly delegate* unmanaged[Cdecl]<byte*, int, MemLabelId, ObjectCreationMode, void*> s_ProduceV5_5__32;

        readonly delegate* unmanaged[Cdecl]<byte*, int, MemLabelId*, ObjectCreationMode, void*> s_ProduceV5_5__64;

        readonly delegate* unmanaged[Cdecl]<byte*, byte*, int, MemLabelId, ObjectCreationMode, void*> s_ProduceV2017_2;

        readonly delegate* unmanaged[Cdecl]<byte*, byte*, int, MemoryLabelIdentifier, ObjectCreationMode, void*> s_ProduceV2023_1_0a2;

        bool HasGetSceneVisibilityState => version >= UnityVersion.Unity2019_1;

        bool HasGetSpriteAtlasDatabase => version >= UnityVersion.Unity2017_1;

        bool HasGetTimeManager => false;

        public NativeObjectFactory(UnityVersion version, SymbolResolver resolver)
        {
            this.version  = version;
            this.resolver = resolver;

            if (HasGetTimeManager)
                s_GetTimeManager = (delegate* unmanaged[Cdecl]<void*>)resolver.Resolve($"?GetTimeManager@@YAA{NameMangling.Ptr64}AVTimeManager@@XZ");

            if (HasGetSpriteAtlasDatabase)
                s_GetSpriteAtlasDatabase = (delegate* unmanaged[Cdecl]<void*>)resolver.Resolve($"?GetSpriteAtlasDatabase@@YAA{NameMangling.Ptr64}AVSpriteAtlasDatabase@@XZ");

            if (HasGetSceneVisibilityState)
                s_GetSceneVisibilityState = (delegate* unmanaged[Cdecl]<void*>)resolver.Resolve($"?GetSceneVisibilityState@@YAA{NameMangling.Ptr64}AVSceneVisibilityState@@XZ");

            s_GetInspectorExpandedState = (delegate* unmanaged[Cdecl]<void*>)resolver.Resolve($"?GetInspectorExpandedState@@YAA{NameMangling.Ptr64}AVInspectorExpandedState@@XZ");
            s_GetInspectorExpandedState = (delegate* unmanaged[Cdecl]<void*>)resolver.Resolve($"?GetInspectorExpandedState@@YAA{NameMangling.Ptr64}AVInspectorExpandedState@@XZ");
            s_GetAnnotationManager      = (delegate* unmanaged[Cdecl]<void*>)resolver.Resolve($"?GetAnnotationManager@@YAA{NameMangling.Ptr64}AVAnnotationManager@@XZ");
            s_GetMonoManager            = (delegate* unmanaged[Cdecl]<void*>)resolver.Resolve($"?GetMonoManager@@YAA{NameMangling.Ptr64}AVMonoManager@@XZ");

            if (version < UnityVersion.Unity3_5)
                s_ProduceV3_4 = (delegate* unmanaged[Cdecl]<int, int, void*, ObjectCreationMode, void*>)resolver.Resolve($"?Produce@Object@@SAP{NameMangling.Ptr64}AV1@HHP{NameMangling.Ptr64}AVBaseAllocator@@W4ObjectCreationMode@@@Z");
            else if (version < UnityVersion.Unity5_5)
            {
                var address = resolver.Resolve($"?Produce@Object@@SAP{NameMangling.Ptr64}AV1@HHUMemLabelId@@W4ObjectCreationMode@@@Z");
                if (System.Environment.Is64BitProcess)
                    s_ProduceV3_5__64 = (delegate* unmanaged[Cdecl]<int, int, MemLabelId*, ObjectCreationMode, void*>)address;
                else
                    s_ProduceV3_5__32 = (delegate* unmanaged[Cdecl]<int, int, MemLabelId, ObjectCreationMode, void*>)address;
            }
            else if (version < UnityVersion.Unity2017_2)
            {
                var address = resolver.Resolve($"?Produce@Object@@SAP{NameMangling.Ptr64}AV1@P{NameMangling.Ptr64}BVType@Unity@@HUMemLabelId@@W4ObjectCreationMode@@@Z");
                if (System.Environment.Is64BitProcess)
                    s_ProduceV5_5__64 = (delegate* unmanaged[Cdecl]<byte*, int, MemLabelId*, ObjectCreationMode, void*>)address;
                else
                    s_ProduceV5_5__32 = (delegate* unmanaged[Cdecl]<byte*, int, MemLabelId, ObjectCreationMode, void*>)address;
            }
            else
            {
                // https://github.com/DaZombieKiller/TypeTreeDumper/issues/42
                var symbolName = version < new UnityVersion(6000, 2, 0, UnityVersionType.Alpha, 8)
                    ? $"?Produce@Object@@CAP{NameMangling.Ptr64}AV1@P{NameMangling.Ptr64}BVType@Unity@@0HUMemLabelId@@W4ObjectCreationMode@@@Z"
                    : $"?Produce@Object@@CAP{NameMangling.Ptr64}AV1@P{NameMangling.Ptr64}BVType@Unity@@0UEntityId@@UMemLabelId@@W4ObjectCreationMode@@@Z";
                s_ProduceV2017_2 = (delegate* unmanaged[Cdecl]<byte*, byte*, int, MemLabelId, ObjectCreationMode, void*>)resolver.Resolve(symbolName);
                s_ProduceV2023_1_0a2 = (delegate* unmanaged[Cdecl]<byte*, byte*, int, MemoryLabelIdentifier, ObjectCreationMode, void*>)s_ProduceV2017_2;
            }

            if (version >= UnityVersion.Unity3_5 && version < UnityVersion.Unity2022_2)
            {
                kMemBaseObject = resolver.Resolve<MemLabelId>(
                    "?kMemBaseObject@@3UMemLabelId@@A",
                    "?kMemBaseObject@@3UkMemBaseObjectStruct@@A"
                );
            }
        }

        public NativeObject GetSpriteAtlasDatabase()
        {
            return new NativeObject(s_GetSpriteAtlasDatabase(), this, PersistentTypeID.SpriteAtlasDatabase, version);
        }

        public NativeObject GetSceneVisibilityState()
        {
            return new NativeObject(s_GetSceneVisibilityState(), this, PersistentTypeID.SceneVisibilityState, version);
        }

        public NativeObject GetInspectorExpandedState()
        {
            return new NativeObject(s_GetInspectorExpandedState(), this, PersistentTypeID.InspectorExpandedState, version);
        }

        public NativeObject GetAnnotationManager()
        {
            return new NativeObject(s_GetAnnotationManager(), this, PersistentTypeID.AnnotationManager, version);
        }

        public NativeObject GetMonoManager()
        {
            return new NativeObject(s_GetMonoManager(), this, PersistentTypeID.MonoManager, version);
        }

        public NativeObject GetTimeManager()
        {
            return new NativeObject(s_GetTimeManager(), this, PersistentTypeID.TimeManager, version);
        }

        public NativeObject Produce(RuntimeTypeInfo type, int instanceID, ObjectCreationMode creationMode)
        {
            // TODO: Support producing abstract types. To do this, the following steps are necessary:
            //       1. Replace T::VirtualRedirectTransfer with T::Transfer. This can be done by either
            //          hooking the method via EasyHook, or modifying the virtual function table.
            //          This works because both methods have compatible signatures.
            //       2. Create a new Factory method for the type, by locating its constructor function
            //          and using that to create a new delegate.
            //       3. Create a new RuntimeTypeInfo based on the original, with the new Factory method.
            //          It also needs to have the IsAbstract field set to false.
            //       4. Hook T::GetTypeVirtualInternal to return the appropriate RuntimeTypeInfo.
            if (type.IsAbstract)
                return null;

            void* ptr;
            if (version < UnityVersion.Unity3_5)
            {
                ptr = s_ProduceV3_4((int)type.PersistentTypeID, instanceID, null, creationMode);
            }
            else if (version < UnityVersion.Unity5_5)
            {
                if (System.Environment.Is64BitProcess)
                {
                    // Win64 passes this by-value struct indirectly through an aligned stack copy.
                    MemLabelId* label = stackalloc MemLabelId[1];
                    *label = *kMemBaseObject;
                    ptr = s_ProduceV3_5__64((int)type.PersistentTypeID, instanceID, label, creationMode);
                }
                else
                {
                    ptr = s_ProduceV3_5__32((int)type.PersistentTypeID, instanceID, *kMemBaseObject, creationMode);
                }
            }
            else if (version < UnityVersion.Unity2017_2)
            {
                fixed (byte* typePtr = &type.GetPinnableReference())
                {
                    if (System.Environment.Is64BitProcess)
                    {
                        // Win64 passes this by-value struct indirectly through an aligned stack copy.
                        MemLabelId* label = stackalloc MemLabelId[1];
                        *label = *kMemBaseObject;
                        ptr = s_ProduceV5_5__64(typePtr, instanceID, label, creationMode);
                    }
                    else
                    {
                        ptr = s_ProduceV5_5__32(typePtr, instanceID, *kMemBaseObject, creationMode);
                    }
                }
            }
            else
            {
                // TODO: Why does this take two types?
                // The first type parameter is the source type.
                // The second type parameter is the destination type. If default, this function returns null.
                fixed (byte* typePtr = &type.GetPinnableReference())
                {
                    if (version < UnityVersion.Unity2023_1_0a2)
                    {
                        MemLabelId labelId = kMemBaseObject != null ? *kMemBaseObject : MemLabelId.DefaultMemBaseObject_2020_2_6;
                        ptr = s_ProduceV2017_2(typePtr, typePtr, instanceID, labelId, creationMode);
                    }
                    else
                    {
                        MemoryLabelIdentifier labelId = kMemBaseObject != null ? *(MemoryLabelIdentifier*)kMemBaseObject : MemLabelId.DefaultMemBaseObject_2020_2_6.Identifier;
                        ptr = s_ProduceV2023_1_0a2(typePtr, typePtr, instanceID, labelId, creationMode);
                    }
                }
            }

            return ptr == null ? null : new NativeObject(ptr, this, type.PersistentTypeID, version);
        }

        public NativeObject GetOrProduce(RuntimeTypeInfo type) => type.PersistentTypeID switch
        {
            PersistentTypeID.SpriteAtlasDatabase => GetSpriteAtlasDatabase(),
            PersistentTypeID.SceneVisibilityState => GetSceneVisibilityState(),
            PersistentTypeID.InspectorExpandedState => GetInspectorExpandedState(),
            PersistentTypeID.AnnotationManager => GetAnnotationManager(),
            PersistentTypeID.MonoManager => GetMonoManager(),
            //PersistentTypeID.TimeManager => GetTimeManager(),
            _ => Produce(type, 0, ObjectCreationMode.Default),
        };
    }
}
