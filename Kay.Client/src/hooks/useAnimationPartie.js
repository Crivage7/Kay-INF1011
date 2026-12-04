import { useEffect, useState } from 'react';
import { preparerAnimation } from '../logique/animation.js';

/**
 * Une trace n'est lue que si un nouveau coup est observé en direct.
 * Le chargement initial, un rafraîchissement et les doublons SignalR ne la rejouent pas.
 */
export function useAnimationPartie(partie, session) {
    const code = session?.code;
    const [dernierVu, setDernierVu] = useState(null);
    const [lecture, setLecture] = useState(null);
    const valide = Boolean(partie && code && partie.code === code);
    const actuel = valide
        ? { code, numero: partie.numeroDernierCoup, version: partie.version }
        : null;

    // Mise à jour dérivée des propriétés pendant le rendu (avec garde contre les boucles).
    if ((actuel === null && dernierVu !== null) ||
        (actuel && (dernierVu?.code !== actuel.code ||
            actuel.version > dernierVu.version))) {
        const consecutif = dernierVu?.code === actuel?.code &&
            actuel.numero === dernierVu.numero + 1;
        const images = consecutif ? preparerAnimation(partie) : null;
        setDernierVu(actuel);
        if (consecutif) {
            setLecture(images?.length > 1
                ? { code, numero: actuel.numero, images, index: 0 }
                : null);
        } else if (!dernierVu || dernierVu.code !== code ||
            actuel.numero < dernierVu.numero || actuel.numero > dernierVu.numero + 1) {
            // Une confirmation ou une simple diffusion du même coup ne coupe pas la lecture.
            setLecture(null);
        }
    }

    useEffect(() => {
        if (!lecture) return;
        const duree = Math.max(35, Math.min(280, Math.round(6500 / lecture.images.length)));
        const minuterie = window.setTimeout(() => {
            setLecture(ancienne => {
                if (!ancienne || ancienne.index >= ancienne.images.length - 1) return null;
                return { ...ancienne, index: ancienne.index + 1 };
            });
        }, duree);
        return () => window.clearTimeout(minuterie);
    }, [lecture]);

    const actif = valide && lecture?.code === code &&
        partie.numeroDernierCoup === lecture?.numero;
    return {
        animationEnCours: Boolean(actif),
        imageAnimation: actif ? lecture.images[lecture.index] : null,
        passerAnimation: () => setLecture(null),
    };
}
