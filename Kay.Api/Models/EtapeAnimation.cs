namespace Kay.Api.Models;

public enum TypeEtapeAnimation
{
    Retrait,
    Depot,
    Relais,
    Capture,
    MiseEnReserve,
    RepriseReserve,
    ReserveVersReceptacle
}

public sealed record EtapeAnimation(
    TypeEtapeAnimation Type,
    int Position,
    int Quantite = 1
);
