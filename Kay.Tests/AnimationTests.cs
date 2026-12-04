using Kay.Api.Models;
using Kay.Api.Services;

namespace Kay.Tests;

[TestClass]
public class AnimationTests
{
    [TestMethod]
    public void DistribuerEtCapturer_EnregistreChaqueGraineDeposee()
    {
        // Plateau de test : une graine dans le trou 0.
        int[] cases = { 1, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0 };

        Plateau plateau = Plateau.Depuis(cases);
        Joueur joueur = new Joueur(1, "Alice", 0);
        var regles = new ReglesKay();

        // Exécuter un coup.
        ResultatDistribution resultat =
            regles.DistribuerEtCapturer(plateau, joueur, 0);

        // Vérifier les étapes enregistrées.
        Assert.HasCount(2, resultat.Etapes);

        Assert.AreEqual(
            TypeEtapeAnimation.Retrait,
            resultat.Etapes[0].Type);

        Assert.AreEqual(0, resultat.Etapes[0].Position);
        Assert.AreEqual(1, resultat.Etapes[0].Quantite);

        Assert.AreEqual(
            TypeEtapeAnimation.Depot,
            resultat.Etapes[1].Type);

        Assert.AreEqual(1, resultat.Etapes[1].Position);
        Assert.AreEqual(1, resultat.Etapes[1].Quantite);

        // Vérifier le résultat réel sur le plateau.
        Assert.AreEqual(0, plateau.ObtenirCase(0).NombreGraines);
        Assert.AreEqual(1, plateau.ObtenirCase(1).NombreGraines);
    }

    [TestMethod]
    public void DistribuerEtCapturer_EnregistreUnRelais()
    {
        // Le trou 0 contient 2 graines et le trou 2 en contient 1.
        int[] cases =
        {
            2, 0, 1, 0, 0, 0,
            0, 0, 0, 0, 0, 0
        };

        Plateau plateau = Plateau.Depuis(cases);
        Joueur joueur = new Joueur(1, "Alice", 0);
        var regles = new ReglesKay();

        ResultatDistribution resultat =
            regles.DistribuerEtCapturer(plateau, joueur, 0);

        // Retrait du trou 0.
        Assert.AreEqual(TypeEtapeAnimation.Retrait, resultat.Etapes[0].Type);
        Assert.AreEqual(2, resultat.Etapes[0].Quantite);

        // Dépôts dans les trous 1 et 2.
        Assert.AreEqual(TypeEtapeAnimation.Depot, resultat.Etapes[1].Type);
        Assert.AreEqual(1, resultat.Etapes[1].Position);

        Assert.AreEqual(TypeEtapeAnimation.Depot, resultat.Etapes[2].Type);
        Assert.AreEqual(2, resultat.Etapes[2].Position);

        // Le trou 2 contient désormais 2 graines : relais.
        Assert.AreEqual(TypeEtapeAnimation.Relais, resultat.Etapes[3].Type);
        Assert.AreEqual(2, resultat.Etapes[3].Position);
        Assert.AreEqual(2, resultat.Etapes[3].Quantite);

        // Les deux graines reprises sont distribuées.
        Assert.AreEqual(TypeEtapeAnimation.Depot, resultat.Etapes[4].Type);
        Assert.AreEqual(3, resultat.Etapes[4].Position);

        Assert.AreEqual(TypeEtapeAnimation.Depot, resultat.Etapes[5].Type);
        Assert.AreEqual(4, resultat.Etapes[5].Position);

        Assert.HasCount(6, resultat.Etapes);

        // Le trou du relais doit être vide.
        Assert.AreEqual(0, plateau.ObtenirCase(2).NombreGraines);
    }

    [TestMethod]
    public void DistribuerEtCapturer_EnregistreUneCapture()
    {
        // Le trou 1 contient 3 graines.
        // La graine du trou 0 complète ce trou à 4.
        int[] cases =
        {
            1, 3, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0
        };

        Plateau plateau = Plateau.Depuis(cases);
        Joueur joueur = new Joueur(1, "Alice", 0);
        var regles = new ReglesKay();

        ResultatDistribution resultat =
            regles.DistribuerEtCapturer(plateau, joueur, 0);

        Assert.AreEqual(IssueDistribution.Capture, resultat.Issue);

        Assert.HasCount(3, resultat.Etapes);

        // Le joueur prend une graine dans le trou 0.
        Assert.AreEqual(
            new EtapeAnimation(TypeEtapeAnimation.Retrait, 0, 1),
            resultat.Etapes[0]);

        // Il la dépose dans le trou 1.
        Assert.AreEqual(
            new EtapeAnimation(TypeEtapeAnimation.Depot, 1, 1),
            resultat.Etapes[1]);

        // Le trou 1 atteint 4 graines : capture.
        Assert.AreEqual(
            new EtapeAnimation(TypeEtapeAnimation.Capture, 1, 4),
            resultat.Etapes[2]);

        // Vérification du plateau final.
        Assert.AreEqual(0, plateau.ObtenirCase(1).NombreGraines);
        Assert.AreEqual(4, plateau.ObtenirReceptacle(0).NombreGraines);
        Assert.AreEqual(4, resultat.GrainesCapturees);
    }

    [TestMethod]
    public void DistribuerDeuxLots_EnregistreMiseEnReserveEtRepriseApresMort()
    {
        int[] cases =
        {
            1, 0, 0, 1, 0, 0,
            1, 0, 0, 0, 0, 0
        };

        Plateau plateau = Plateau.Depuis(cases);
        Joueur joueur = new Joueur(1, "Alice", 0);
        var regles = new ReglesKay();

        ResultatDistribution resultat =
            regles.DistribuerDeuxLots(plateau, joueur, 0, 3);

        // Le deuxième lot est d'abord mis en réserve.
        Assert.AreEqual(
            new EtapeAnimation(TypeEtapeAnimation.MiseEnReserve, 3, 1),
            resultat.Etapes[0]);

        // Le premier lot est distribué.
        Assert.AreEqual(
            new EtapeAnimation(TypeEtapeAnimation.Retrait, 0, 1),
            resultat.Etapes[1]);

        Assert.AreEqual(
            new EtapeAnimation(TypeEtapeAnimation.Depot, 1, 1),
            resultat.Etapes[2]);

        // Le joueur est mort : le lot conservé est repris.
        Assert.AreEqual(
            new EtapeAnimation(TypeEtapeAnimation.RepriseReserve, 3, 1),
            resultat.Etapes[3]);

        // Le lot conservé est distribué dans le trou suivant.
        Assert.AreEqual(
            new EtapeAnimation(TypeEtapeAnimation.Depot, 4, 1),
            resultat.Etapes[4]);

        Assert.HasCount(5, resultat.Etapes);
        Assert.IsTrue(resultat.LotConserveJoue);
        Assert.IsNull(plateau.ObtenirLotConserve(0));
    }

    [TestMethod]
    public void DistribuerDeuxLots_Capture_ConserveLeSecondLot()
    {
        int[] cases =
        {
            1, 3, 0, 1, 0, 1,
            1, 0, 0, 0, 0, 0
        };

        Plateau plateau = Plateau.Depuis(cases);
        Joueur joueur = new Joueur(1, "Alice", 0);
        var regles = new ReglesKay();

        ResultatDistribution resultat =
            regles.DistribuerDeuxLots(plateau, joueur, 0, 3);

        // La dernière graine complète le trou 1 à quatre graines.
        Assert.AreEqual(IssueDistribution.Capture, resultat.Issue);
        Assert.AreEqual(4, resultat.GrainesCapturees);

        // Le deuxième lot reste en réserve.
        Assert.IsFalse(resultat.LotConserveJoue);
        Assert.IsNotNull(plateau.ObtenirLotConserve(0));
        Assert.AreEqual(1, plateau.ObtenirLotConserve(0)!.Graines);

        // La mise en réserve doit être enregistrée.
        Assert.AreEqual(
            new EtapeAnimation(TypeEtapeAnimation.MiseEnReserve, 3, 1),
            resultat.Etapes[0]);

        // Aucune reprise de réserve après une capture.
        Assert.IsFalse(resultat.Etapes.Any(
            e => e.Type == TypeEtapeAnimation.RepriseReserve));

        // Les graines capturées sont bien dans le réceptacle.
        Assert.AreEqual(4, plateau.ObtenirReceptacle(0).NombreGraines);
    }

    [TestMethod]
public void DistribuerDeuxLots_Etapes_ReconstruisentLePlateauFinal()
{
    int[] cases =
    {
        1, 0, 0, 1, 0, 0,
        1, 0, 0, 0, 0, 0
    };

    Plateau plateau = Plateau.Depuis(cases);
    Joueur joueur = new Joueur(1, "Alice", 0);
    var regles = new ReglesKay();

    ResultatDistribution resultat =
        regles.DistribuerDeuxLots(plateau, joueur, 0, 3);

    // Copie du plateau initial pour rejouer les événements.
    int[] animation = (int[])cases.Clone();
    int reserve = 0;
    int captures = 0;

    foreach (EtapeAnimation etape in resultat.Etapes)
    {
        switch (etape.Type)
        {
            case TypeEtapeAnimation.Retrait:
            case TypeEtapeAnimation.Relais:
                animation[etape.Position] -= etape.Quantite;
                break;

            case TypeEtapeAnimation.Depot:
                animation[etape.Position] += etape.Quantite;
                break;

            case TypeEtapeAnimation.Capture:
                animation[etape.Position] -= etape.Quantite;
                captures += etape.Quantite;
                break;

            case TypeEtapeAnimation.MiseEnReserve:
                animation[etape.Position] -= etape.Quantite;
                reserve += etape.Quantite;
                break;

            case TypeEtapeAnimation.RepriseReserve:
                reserve -= etape.Quantite;
                break;
        }

        // Aucun mouvement ne doit produire un nombre négatif.
        Assert.IsTrue(
            animation.All(n => n >= 0),
            "Une étape retire plus de graines que disponibles.");

        Assert.IsGreaterThanOrEqualTo( 0, reserve);
    }

    // Chaque trou animé doit correspondre au plateau réel.
    for (int i = 0; i < Plateau.NombreCases; i++)
    {
        Assert.AreEqual(
            plateau.ObtenirCase(i).NombreGraines,
            animation[i],
            $"Différence dans le trou {i}");
    }

    Assert.AreEqual(
        plateau.ObtenirReceptacle(0).NombreGraines,
        captures);

    Assert.AreEqual(0, reserve);
    Assert.IsNull(plateau.ObtenirLotConserve(0));
    }

    [TestMethod]
    public void DistribuerDeuxLots_Capture_ConserveToutesLesGraines()
    {
        int[] cases =
        {
            1, 3, 0, 1, 0, 1,
            1, 0, 0, 0, 0, 0
        };

        Plateau plateau = Plateau.Depuis(cases);
        Joueur joueur = new Joueur(1, "Alice", 0);
        var regles = new ReglesKay();

        int totalInitial = cases.Sum();

        regles.DistribuerDeuxLots(plateau, joueur, 0, 3);

        int grainesDansTrous =
            plateau.Cases.Sum(c => c.NombreGraines);

        int grainesDansReceptacles =
            plateau.Receptacles.Sum(r => r.NombreGraines);

        int grainesEnReserve =
            Enumerable.Range(0, 2)
                .Sum(r => plateau.ObtenirLotConserve(r)?.Graines ?? 0);

        int totalFinal =
            grainesDansTrous +
            grainesDansReceptacles +
            grainesEnReserve;

        Assert.AreEqual(totalInitial, totalFinal);
    }


    [TestMethod]
    public void Partie_JouerCase_ExposeTraceEtPlateauPrecedent()
    {
        var partie = Kay.Tests.Outils.Fabrique.PartieEnCours(
            [1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0]);
        partie.JouerCase(1, 0);

        Assert.AreEqual(1, partie.NumeroDernierCoup);
        Assert.AreEqual(1, partie.JoueurDernierCoupId);
        Assert.IsNotNull(partie.PlateauAvantDernierCoup);
        Assert.IsNotNull(partie.PlateauApresDernierSemis);
        Assert.AreEqual(1, partie.PlateauAvantDernierCoup.ObtenirCase(0).NombreGraines);
        Assert.AreEqual(0, partie.PlateauApresDernierSemis.ObtenirCase(0).NombreGraines);
        Assert.HasCount(2, partie.DernieresEtapes);

        var dto = Kay.Api.DTOs.PartieDto.Depuis(partie, 2);
        Assert.AreEqual(1, dto.NumeroDernierCoup);
        Assert.AreEqual(1, dto.JoueurDernierCoupId);
        Assert.IsNotNull(dto.CasesAvantDernierCoup);
        Assert.IsNotNull(dto.CasesApresDernierSemis);
        Assert.IsNotNull(dto.ReceptaclesAvantDernierCoup);
        Assert.IsNotNull(dto.ReservesAvantDernierCoup);
        Assert.IsNotNull(dto.ReservesApresDernierSemis);
    }

    [TestMethod]
    public void Partie_FinDeManche_ConserveInstantaneAvantRedistribution()
    {
        // La dernière graine de la rangée J1 est déposée dans la rangée J2.
        var partie = Kay.Tests.Outils.Fabrique.PartieEnCours(
            [0, 0, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0],
            receptacleJ1: 24, receptacleJ2: 22);
        partie.JouerCase(1, 5);

        Assert.IsNotNull(partie.PlateauApresDernierSemis);
        Assert.AreEqual(0, partie.PlateauApresDernierSemis.CompterGraines(0));
        Assert.AreEqual(1, partie.PlateauApresDernierSemis.ObtenirCase(6).NombreGraines);
        Assert.AreEqual(1, partie.NumeroDernierCoup);
        Assert.AreEqual(EtatPartie.FinDeManche, partie.Etat);
    }

    [TestMethod]
    public void DistribuerDeuxLots_FinDeManche_TraceRangementReserve()
    {
        Plateau plateau = Plateau.Depuis(
            [1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0]);
        ResultatDistribution resultat = new ReglesKay().DistribuerDeuxLots(
            plateau, new Joueur(1, "Alice", 0), 0, 3);

        Assert.IsTrue(resultat.Etapes.Any(e =>
            e.Type == TypeEtapeAnimation.ReserveVersReceptacle &&
            e.Position == 3 && e.Quantite == 1));
        Assert.AreEqual(1, plateau.ObtenirReceptacle(0).NombreGraines);
        Assert.IsNull(plateau.ObtenirLotConserve(0));
    }

}