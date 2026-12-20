
CREATE OR REPLACE FUNCTION verifier_kilometrage()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.kilometrage < OLD.kilometrage THEN
        RAISE EXCEPTION 'Le kilometrage ne peut pas diminuer';
END IF;

RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_verifier_kilometrage
    BEFORE UPDATE OF kilometrage ON vehicule
    FOR EACH ROW
    EXECUTE FUNCTION verifier_kilometrage();


CREATE OR REPLACE FUNCTION verifier_date_rendezvous()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.date_rendez_vous < CURRENT_DATE THEN
        RAISE EXCEPTION 'La date du rendez-vous ne peut pas etre dans le passe';
END IF;

RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_verifier_date_rendezvous
    BEFORE INSERT OR UPDATE OF date_rendez_vous ON rendezvous
    FOR EACH ROW
    EXECUTE FUNCTION verifier_date_rendezvous();


CREATE OR REPLACE FUNCTION verifier_etat_reparation()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.etat = OLD.etat THEN
        RETURN NEW;
END IF;

    IF (OLD.etat = 'ouvert' AND NEW.etat = 'en cours')
        OR (OLD.etat = 'en cours' AND NEW.etat = 'terminé')
        OR (OLD.etat = 'terminé' AND NEW.etat = 'facturé') THEN
        RETURN NEW;
END IF;

    RAISE EXCEPTION 'Transition etat de reparation interdite';
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_verifier_etat_reparation
    BEFORE UPDATE OF etat ON reparation
    FOR EACH ROW
    EXECUTE FUNCTION verifier_etat_reparation();


CREATE OR REPLACE FUNCTION verifier_stock_disponible()
RETURNS TRIGGER AS $$
DECLARE
stock_disponible INTEGER;
    quantite_demandee INTEGER;
BEGIN
SELECT quantite_stock INTO stock_disponible
FROM piecedetachee
WHERE reference = NEW.referencepiece
    FOR UPDATE;

quantite_demandee := NEW.quantite;

    IF TG_OP = 'UPDATE' THEN
        IF NEW.referencepiece = OLD.referencepiece THEN
            quantite_demandee := NEW.quantite - OLD.quantite;
END IF;
END IF;

    IF quantite_demandee > stock_disponible THEN
        RAISE EXCEPTION 'Stock insuffisant pour la piece %',
            NEW.referencepiece;
END IF;

RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_verifier_stock_disponible
    BEFORE INSERT OR UPDATE ON necessite
                         FOR EACH ROW
                         EXECUTE FUNCTION verifier_stock_disponible();


CREATE OR REPLACE FUNCTION actualiser_stock()
RETURNS TRIGGER AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
UPDATE piecedetachee
SET quantite_stock = quantite_stock - NEW.quantite
WHERE reference = NEW.referencepiece;

ELSIF TG_OP = 'UPDATE' THEN
UPDATE piecedetachee
SET quantite_stock = quantite_stock + OLD.quantite
WHERE reference = OLD.referencepiece;

UPDATE piecedetachee
SET quantite_stock = quantite_stock - NEW.quantite
WHERE reference = NEW.referencepiece;

ELSIF TG_OP = 'DELETE' THEN
UPDATE piecedetachee
SET quantite_stock = quantite_stock + OLD.quantite
WHERE reference = OLD.referencepiece;
END IF;

RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_actualiser_stock
    AFTER INSERT OR UPDATE OR DELETE ON necessite
    FOR EACH ROW
    EXECUTE FUNCTION actualiser_stock();


CREATE OR REPLACE FUNCTION enregistrer_mouvement_stock()
RETURNS TRIGGER AS $$
BEGIN
    IF TG_OP = 'INSERT' THEN
        INSERT INTO mouvement_stock
            (date_mouvement, type_mouvement, quantite, referencepiece)
        VALUES
            (CURRENT_DATE, 'sortie', NEW.quantite, NEW.referencepiece);

    ELSIF TG_OP = 'UPDATE' THEN
        IF NEW.referencepiece <> OLD.referencepiece THEN
            INSERT INTO mouvement_stock
                (date_mouvement, type_mouvement, quantite, referencepiece)
            VALUES
                (CURRENT_DATE, 'entree', OLD.quantite, OLD.referencepiece),
                (CURRENT_DATE, 'sortie', NEW.quantite, NEW.referencepiece);

        ELSIF NEW.quantite > OLD.quantite THEN
            INSERT INTO mouvement_stock
                (date_mouvement, type_mouvement, quantite, referencepiece)
            VALUES
                (CURRENT_DATE, 'sortie',
                 NEW.quantite - OLD.quantite, NEW.referencepiece);

        ELSIF NEW.quantite < OLD.quantite THEN
            INSERT INTO mouvement_stock
                (date_mouvement, type_mouvement, quantite, referencepiece)
            VALUES
                (CURRENT_DATE, 'entree',
                 OLD.quantite - NEW.quantite, NEW.referencepiece);
END IF;

    ELSIF TG_OP = 'DELETE' THEN
        INSERT INTO mouvement_stock
            (date_mouvement, type_mouvement, quantite, referencepiece)
        VALUES
            (CURRENT_DATE, 'entree', OLD.quantite, OLD.referencepiece);
END IF;

RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_enregistrer_mouvement_stock
    AFTER INSERT OR UPDATE OR DELETE ON necessite
    FOR EACH ROW
    EXECUTE FUNCTION enregistrer_mouvement_stock();


CREATE OR REPLACE FUNCTION reapprovisionner_stock()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.type_mouvement = 'entree'
        AND pg_trigger_depth() = 1 THEN

UPDATE piecedetachee
SET quantite_stock = quantite_stock + NEW.quantite
WHERE reference = NEW.referencepiece;
END IF;

RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_reapprovisionner_stock
    AFTER INSERT ON mouvement_stock
    FOR EACH ROW
    EXECUTE FUNCTION reapprovisionner_stock();


CREATE OR REPLACE FUNCTION verifier_rendezvous_realise()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.statut = 'réalisé' THEN
        IF NOT EXISTS (
            SELECT 1
            FROM reparation
            WHERE numero = NEW.numeroreparation
            AND date_cloture IS NOT NULL
        ) THEN
            RAISE EXCEPTION
                'Un rendez-vous realise doit avoir une reparation cloturee';
END IF;
END IF;

RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_verifier_rendezvous_realise
    BEFORE INSERT OR UPDATE ON rendezvous
                         FOR EACH ROW
                         EXECUTE FUNCTION verifier_rendezvous_realise();


CREATE OR REPLACE FUNCTION verifier_facturation()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.etat = 'facturé' THEN
        IF NEW.date_cloture IS NULL THEN
            RAISE EXCEPTION
                'La reparation doit etre cloturee avant facturation';
END IF;

        IF NEW.numero_facture IS NULL THEN
            RAISE EXCEPTION
                'Une reparation facturee doit posseder une facture';
END IF;
END IF;

    IF NEW.date_cloture IS NULL AND EXISTS (
        SELECT 1
        FROM rendezvous
        WHERE numeroreparation = NEW.numero
        AND statut = 'réalisé'
    ) THEN
        RAISE EXCEPTION
            'Le rendez-vous associe est deja realise';
END IF;

RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_verifier_facturation
    BEFORE INSERT OR UPDATE ON reparation
                         FOR EACH ROW
                         EXECUTE FUNCTION verifier_facturation();


CREATE OR REPLACE FUNCTION verifier_date_reparation()
RETURNS TRIGGER AS $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM rendezvous
        WHERE numeroreparation = NEW.numero
        AND date_rendez_vous > NEW.date_ouverture
    ) THEN
        RAISE EXCEPTION
            'La date ouverture est anterieure au rendez-vous';
END IF;

RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_verifier_date_reparation
    BEFORE UPDATE OF date_ouverture ON reparation
    FOR EACH ROW
    EXECUTE FUNCTION verifier_date_reparation();


CREATE OR REPLACE FUNCTION verifier_lien_reparation()
RETURNS TRIGGER AS $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM reparation
        WHERE numero = NEW.numeroreparation
        AND date_ouverture < NEW.date_rendez_vous
    ) THEN
        RAISE EXCEPTION
            'La date ouverture est anterieure au rendez-vous';
END IF;

RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_verifier_lien_reparation
    BEFORE INSERT OR UPDATE ON rendezvous
                         FOR EACH ROW
                         EXECUTE FUNCTION verifier_lien_reparation();
