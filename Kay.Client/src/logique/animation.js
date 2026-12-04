/**
 * Rejoue une trace produite par ReglesKay, sans modifier les données du serveur.
 * Chaque image possède les trous, les réceptacles et les réserves au même instant.
 */
export function reconstruireAnimation(casesInitiales, etapes, receptaclesInitiaux = [0, 0], reservesInitiales = [0, 0], joueurId = 1) {
    const cases = casesInitiales.map(trou => ({ ...trou }));
    const receptacles = [...receptaclesInitiaux];
    const reserves = [...reservesInitiales];
    const images = [];
    for (const etape of etapes) {
        const { type, position, quantite } = etape;
        const trou = cases[position];
        if (!trou || !Number.isInteger(quantite) || quantite < 1 || !Number.isInteger(position)) {
            throw new Error('Étape d’animation invalide.');
        }
        const rangee = Math.floor(position / 6);
        switch (type) {
            case 'Retrait':
            case 'Relais':
                trou.nombreGraines -= quantite;
                break;
            case 'MiseEnReserve':
                trou.nombreGraines -= quantite;
                reserves[rangee] += quantite;
                break;
            case 'Depot':
                trou.nombreGraines += quantite;
                break;
            case 'Capture':
                trou.nombreGraines -= quantite;
                receptacles[joueurId - 1] += quantite;
                break;
            case 'RepriseReserve':
                reserves[rangee] -= quantite;
                break;
            case 'ReserveVersReceptacle':
                reserves[rangee] -= quantite;
                receptacles[rangee] += quantite;
                break;
            default:
                throw new Error(`Type d’animation inconnu : ${type}`);
        }
        if (trou.nombreGraines < 0 || reserves.some(n => n < 0)) {
            throw new Error('Nombre de graines négatif pendant l’animation.');
        }
        images.push({
            cases: cases.map(c => ({ ...c })),
            receptacles: [...receptacles],
            reserves: [...reserves],
            etape,
        });
    }
    return images;
}

/** Ne pas animer une trace incomplète ou qui diverge de l'état officiel après semis. */
export function preparerAnimation(partie) {
    const initiales = partie?.casesAvantDernierCoup;
    const etapes = partie?.dernieresEtapes;
    const finales = partie?.casesApresDernierSemis ?? partie?.cases;
    const receptaclesFinaux = partie?.receptaclesApresDernierSemis ?? partie?.receptacles;
    if (!Array.isArray(initiales) || !Array.isArray(etapes) || etapes.length === 0 ||
        !Array.isArray(finales) || !Array.isArray(receptaclesFinaux) ||
        !Array.isArray(partie.receptaclesAvantDernierCoup) ||
        !Array.isArray(partie.reservesAvantDernierCoup) ||
        ![1, 2].includes(partie.joueurDernierCoupId)) return null;
    try {
        const images = reconstruireAnimation(initiales, etapes,
            partie.receptaclesAvantDernierCoup, partie.reservesAvantDernierCoup,
            partie.joueurDernierCoupId);
        const dernier = images.at(-1);
        const memeCases = dernier.cases.length === finales.length && finales.every((trou, i) =>
            dernier.cases[i].nombreGraines === trou.nombreGraines &&
            dernier.cases[i].estActive === trou.estActive);
        const memesReceptacles = receptaclesFinaux.every((nombre, i) => dernier.receptacles[i] === nombre);
        const memesReserves = !Array.isArray(partie.reservesApresDernierSemis) ||
            partie.reservesApresDernierSemis.every((n, i) => dernier.reserves[i] === n);
        if (!memeCases || !memesReceptacles || !memesReserves) return null;
        return [{ cases: initiales.map(c => ({ ...c })),
            receptacles: [...partie.receptaclesAvantDernierCoup],
            reserves: [...partie.reservesAvantDernierCoup], etape: null }, ...images];
    } catch {
        return null; // Le plateau officiel reste visible en cas de trace invalide.
    }
}
