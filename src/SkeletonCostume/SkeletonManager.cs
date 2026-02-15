using Mirror;
using MirrorPlumber;
using YAPYAP;

namespace SkeletonCostume;

internal class SkeletonManager : NetworkBehaviour
{
    internal static SkeletonManager? Instance { get; private set; }
    private static readonly Plumber<bool, uint> SetClientSkeleton = new();
    internal static int SkeletonCostumeID = -1;
    private Pawn ConnectedPawn = null!;
    private static bool IsLocalSkeleton = false;
    private bool FirstUpdate = false; //non static so each client has their own FirstUpdate

    private void Awake()
    {
        Plugin.Log.LogDebug("Awake");
        Instance = this;
        ConnectedPawn = gameObject.GetComponent<Pawn>();

        SetClientSkeleton.Create(typeof(SkeletonManager), nameof(SetSkeleton), PlumberBase.NetType.ClientRpc);
        SetClientSkeleton.SetRpcIncludeOwner(true); //need this because it's default disabled
        SetClientSkeleton.SetListener(UpdateClient);

        ConnectedPawn.PawnMaterial.OnCostumeIndexChangedAction += CostumeChange;
    }

    private void Update()
    {
        //Only run the below code once
        if (FirstUpdate)
            return;

        //wait a bit longer for client to be ready
        if (ConnectedPawn.netIdentity.connectionToClient == null || !ConnectedPawn.netIdentity.connectionToClient.isReady)
            return;

        if(ConnectedPawn != Pawn.LocalInstance)
        {
            SetClientSkeleton?.Invoke(this, IsLocalSkeleton, Pawn.LocalInstance.netId);
        }

        //set this true even if the client IS the local client
        FirstUpdate = true;
    }

    private void CostumeChange(int value)
    {
        //dont run this if we are still initializing
        if (!ConnectedPawn.PawnMaterial._initialized || !NetworkServer.active)
            return;

        if (ConnectedPawn.PawnMaterial.costumeLibrary.costumes[value].localisationKey.Equals(Plugin.SkeletonTextKey, System.StringComparison.Ordinal))
            SetSkeleton(true);
        else
            SetSkeleton(false);
    }

    //Method containing Rpc Invoke, should only be run by host player
    public void SetSkeleton(bool value)
    {
        if (!isServer)
            return;

        //runs on server only, due to isServer check
        Plugin.Log.LogDebug($"{ConnectedPawn.PlayerName} is setting itself to the Skeleton Model Costume [ {value} ]");

        //Calls UpdateClient as Rpc for all clients
        SetClientSkeleton?.Invoke(this, value, ConnectedPawn.netId);
    }

    //Actual rpc, should run on all clients
    internal void UpdateClient(bool isEnabled, uint netId)
    {
        //need to ensure we are changing the correct pawn's visuals
        //this script is added to each Pawn player and will run for every pawn, not just the one who called the rpc
        if (ConnectedPawn.netId != netId)
            return;

        Plugin.Log.LogDebug($"Setting {ConnectedPawn.name} to skeleton {isEnabled}");
        //for the purpose of this example mod, we are not using the syncvar IsSkeleton
        ConnectedPawn.PawnMaterial.SetPawnSkeletonVisual(isEnabled);

        //save reference to local player's specific status
        if (ConnectedPawn == Pawn.LocalInstance)
            IsLocalSkeleton = isEnabled;
    }
}
