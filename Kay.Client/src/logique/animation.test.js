import { describe, expect, it } from 'vitest';
import { reconstruireAnimation } from './animation.js';

describe('Animation des graines', () => {
    it('reconstitue un retrait suivi de deux dépôts', () => {
        const cases = [
            { position: 0, nombreGraines: 2, estActive: true },
            { position: 1, nombreGraines: 0, estActive: true },
            { position: 2, nombreGraines: 0, estActive: true },
        ];

        const etapes = [
            { type: 'Retrait', position: 0, quantite: 2 },
            { type: 'Depot', position: 1, quantite: 1 },
            { type: 'Depot', position: 2, quantite: 1 },
        ];

        const images = reconstruireAnimation(cases, etapes);

        expect(images).toHaveLength(3);

        expect(images[0].cases.map(c => c.nombreGraines))
            .toEqual([0, 0, 0]);

        expect(images[1].cases.map(c => c.nombreGraines))
            .toEqual([0, 1, 0]);

        expect(images[2].cases.map(c => c.nombreGraines))
            .toEqual([0, 1, 1]);

        // Le tableau initial doit rester intact.
        expect(cases.map(c => c.nombreGraines))
            .toEqual([2, 0, 0]);
    });

    it('refuse une étape retirant trop de graines', () => {
        const cases = [
            { position: 0, nombreGraines: 1, estActive: true },
        ];

        const etapes = [
            { type: 'Retrait', position: 0, quantite: 2 },
        ];

        expect(() => reconstruireAnimation(cases, etapes))
            .toThrow('Nombre de graines négatif pendant l’animation.');
    });
});
describe('Reconstruction complète des coups', () => {
    it('met la capture dans le réceptacle du joueur actif', () => {
        const cases = Array.from({ length: 12 }, (_, position) => ({
            position, nombreGraines: position === 0 ? 1 : position === 1 ? 3 : 0, estActive: true,
        }));
        const etapes = [
            { type: 'Retrait', position: 0, quantite: 1 },
            { type: 'Depot', position: 1, quantite: 1 },
            { type: 'Capture', position: 1, quantite: 4 },
        ];
        const images = reconstruireAnimation(cases, etapes, [0, 0], [0, 0], 1);
        expect(images.at(-1).receptacles).toEqual([4, 0]);
        expect(images.at(-1).cases[1].nombreGraines).toBe(0);
    });

    it('gère la réserve puis son transfert au réceptacle', () => {
        const cases = Array.from({ length: 12 }, (_, position) => ({
            position, nombreGraines: position === 3 ? 1 : 0, estActive: true,
        }));
        const images = reconstruireAnimation(cases, [
            { type: 'MiseEnReserve', position: 3, quantite: 1 },
            { type: 'ReserveVersReceptacle', position: 3, quantite: 1 },
        ]);
        expect(images[0].reserves).toEqual([1, 0]);
        expect(images[1].reserves).toEqual([0, 0]);
        expect(images[1].receptacles).toEqual([1, 0]);
    });

    it('ignore une trace qui ne correspond pas au plateau officiel', async () => {
        const { preparerAnimation } = await import('./animation.js');
        const initiales = Array.from({ length: 12 }, (_, position) => ({
            position, nombreGraines: position === 0 ? 1 : 0, estActive: true,
        }));
        expect(preparerAnimation({
            casesAvantDernierCoup: initiales,
            cases: initiales,
            receptaclesAvantDernierCoup: [0, 0],
            receptacles: [0, 0],
            reservesAvantDernierCoup: [0, 0],
            joueurDernierCoupId: 1,
            dernieresEtapes: [{ type: 'Depot', position: 1, quantite: 1 }],
        })).toBeNull();
    });
});
