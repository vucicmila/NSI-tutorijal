import { useState, useEffect } from "react";
import { FaCheck, FaTimes } from "react-icons/fa";
import api from "../../api/api";
import TimePicker from "react-time-picker";
import "./EditIznajmljivanje.css";

function EditIznajmljivanje({ iznajmljivanje, onClose, onSuccess }) {
  const [brojClanskeKarte, setBrojClanskeKarte] = useState(iznajmljivanje.clan.brojClanskeKarte);
  const [inventarskiBroj, setInventarskiBroj] = useState(iznajmljivanje.primerak.inventarskiBroj);

  const [datumIznajmljivanja, setDatumIznajmljivanja] = useState(
    iznajmljivanje.datumIznajmljivanja.slice(0, 10)
  );

  const [vremeIznajmljivanja, setVremeIznajmljivanja] = useState(
    iznajmljivanje.datumIznajmljivanja.split("T")[1].slice(0,5)
);
  const [datumVracanja, setDatumVracanja] = useState(
    iznajmljivanje.datumVracanja ? iznajmljivanje.datumVracanja.slice(0, 10) : ""
  );

  useEffect(() => {
    setDatumIznajmljivanja(iznajmljivanje.datumIznajmljivanja.slice(0,10));
    setVremeIznajmljivanja(iznajmljivanje.datumIznajmljivanja.split("T")[1].slice(0,5));
    setDatumVracanja(iznajmljivanje.datumVracanja ? iznajmljivanje.datumVracanja.slice(0, 10) : "");
  }, [iznajmljivanje]);


  const [produziRok, setProduziRok] = useState(false);
  const [error, setError] = useState("");

  const listaSati = Array.from({ length: 24 }, (_, i) => i.toString().padStart(2, "0"));
  const listaMinuta = Array.from({ length: 60 }, (_, i) => i.toString().padStart(2, "0"));

  const formatDateTimeForApi = (isoString) => {
    const [datum, vreme] = isoString.split("T");
    const [yyyy, mm, dd] = datum.split("-");
    const [hh, min] = vreme.split(":");
    return `${dd}.${mm}.${yyyy}. ${hh}:${min}`;
  }

  const handleSave = async () => {
    const [hh, mm] = vremeIznajmljivanja.split(':').map(Number);
    if (mm > 59 || hh > 23) {
        setError("Nevalidno vreme. Minuti moraju biti između 00 i 59.");
        return;
    }
    setError("");
    try {

      const lokalniDatumIznajmljivanja = `${datumIznajmljivanja}T${vremeIznajmljivanja}:00`;
      const dto = {
        ClanBrojClanskeKarte: parseInt(brojClanskeKarte),
        PrimerakInventarskiBroj: inventarskiBroj,
        DatumIznajmljivanja: lokalniDatumIznajmljivanja, 
        DatumVracanja: datumVracanja ? `${datumVracanja}T00:00:00` : null,
        ProduziRok: produziRok
      };

      console.log(iznajmljivanje.primerak.inventarskiBroj);
      console.log(iznajmljivanje.clan.brojClanskeKarte);
      console.log(iznajmljivanje.datumIznajmljivanja);
      console.log(formatDateTimeForApi(iznajmljivanje.datumIznajmljivanja));
    
      await api.put("/Iznajmljivanje/PromeniIznajmljivanje", dto, {
        params: {
          primerakInventarskiBroj: iznajmljivanje.primerak.inventarskiBroj,
          clanBrojClanskeKarte: iznajmljivanje.clan.brojClanskeKarte,
          datumIznajmljivanja: formatDateTimeForApi(iznajmljivanje.datumIznajmljivanja)
        }
      });

      onSuccess?.();   
      onClose();       
    } catch (err) {
      setError(err.response?.data || "Greška pri izmeni iznajmljivanja");
    }
  };

  const handleTimeChange = (newTime) => {
    if (!newTime) {
        setVremeIznajmljivanja("00:00");
        return;
    }
    setVremeIznajmljivanja(newTime);
};

  const handleSatChange = (noviSat) => {
    const [, min] = vremeIznajmljivanja.split(":");
    setVremeIznajmljivanja(`${noviSat}:${min}`);
  };

  const handleMinutChange = (noviMinut) => {
    const [sat, ] = vremeIznajmljivanja.split(":");
    setVremeIznajmljivanja(`${sat}:${noviMinut}`);
  };


  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>Izmena iznajmljivanja</h2>
          <div className="modal-actions-top">
            <button  data-testid="edit-iznajmljivanje-save-btn" onClick={handleSave}><FaCheck /></button>
            <button data-testid="edit-iznajmljivanje-close-btn"  onClick={onClose}><FaTimes /></button>
          </div>
        </div>

        <div className="modal-form">
          <label>Broj članske karte:</label>
          <input data-testid="edit-iznajmljivanje-broj-clanske-karte" value={brojClanskeKarte} onChange={e => setBrojClanskeKarte(e.target.value)} spellCheck={false}/>

          <label>Inventarski broj:</label>
          <input data-testid="edit-iznajmljivanje-inventarski-broj" value={inventarskiBroj} onChange={e => setInventarskiBroj(e.target.value)} spellCheck={false}/>

          <label>Datum iznajmljivanja:</label>
          <input data-testid="edit-iznajmljivanje-datum-iznajmljivanja" type="date" value={datumIznajmljivanja} onChange={e => setDatumIznajmljivanja(e.target.value)} />

          <label>Vreme iznajmljivanja:</label>
             <div className="vreme-select-container">
                <select 
                  data-testid="edit-iznajmljivanje-vreme-iznajmljivanja-sat"
                  value={vremeIznajmljivanja.split(":")[0]} 
                  onChange={(e) => handleSatChange(e.target.value)}
                  className="vreme-select"
                >
                {listaSati.map(s => <option key={s} value={s}>{s} </option>)}
                </select>

                <span className="vreme-separator">:</span>

                <select 
                  data-testid="edit-iznajmljivanje-vreme-iznajmljivanja-minut"
                  value={vremeIznajmljivanja.split(":")[1]} 
                  onChange={(e) => handleMinutChange(e.target.value)}
                  className="vreme-select"
                >
                {listaMinuta.map(m => <option key={m} value={m}>{m} </option>)}
                </select>
            </div>
          <label className="checkbox-row">
            Produži rok za vraćanje:
            <input data-testid="edit-iznajmljivanje-produzi-rok" type="checkbox" checked={produziRok} onChange={e => setProduziRok(e.target.checked)} />
          </label>

          <label>Datum vraćanja:</label>
          <input data-testid="edit-iznajmljivanje-datum-vracanja" type="date" value={datumVracanja} onChange={e => setDatumVracanja(e.target.value)} />
        </div>

        {error && (
            <div className="modal-error">
                <span>{error}</span>
                <button
                className="modal-error-close"
                onClick={() => setError("")}
                >
                ×
                </button>
            </div>
        )}

      </div>
    </div>
  );
}

export default EditIznajmljivanje;
