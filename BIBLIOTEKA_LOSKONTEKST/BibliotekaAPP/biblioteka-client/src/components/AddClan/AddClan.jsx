import { useState, useEffect } from "react";
import { FaTimes } from "react-icons/fa";
import api from "../../api/api";
import "./AddClan.css"; 

function AddClan({ onClose, onSuccess }) {
  const [clan, setClan] = useState({
    BrojClanskeKarte: "",
    ImePrezime: "",
    Email: "",
    Telefon: "",
    Adresa: "",
    DatumUclanjenja: new Date().toISOString().split("T")[0],
    BesplatnaClanarina: "Ne"
  });

  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const fetchNextId = async () => {
      try {
        const res = await api.get("/Clan/NajveciBrojClanskeKarte");
        const nextId = (parseInt(res.data) || 99) + 1; 
        setClan(prev => ({ ...prev, BrojClanskeKarte: nextId }));
      } catch (err) {
        console.error("Greška pri dobavljanju broja karte", err);
      }
    };
    fetchNextId();
  }, []);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setClan(prev => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async () => {
    setError("");
    try {
      setLoading(true);
      const datumUclanjenja = new Date(clan.DatumUclanjenja);
      const vaziDo = new Date(datumUclanjenja);
      vaziDo.setFullYear(vaziDo.getFullYear() + 1);
      const telefon = clan.Telefon == "" ? "" : clan.Telefon;
      await api.post(
      `/Clan/DodajClana/${clan.BrojClanskeKarte}`,
      {
        ImePrezime: clan.ImePrezime,
        Email: clan.Email || null,
        Telefon: clan.Telefon,
        Adresa: clan.Adresa || null,
        DatumUclanjenja: datumUclanjenja.toISOString(),
        ClanarinaVaziDo: vaziDo.toISOString(),
        BesplatnaClanarina: clan.BesplatnaClanarina
      }
    );


      setLoading(false);
      onSuccess?.();
      onClose();
    } catch (err) {
        setLoading(false);
        const data = err.response?.data;

        if (data && typeof data === 'object') {
            setError(data.errors ? Object.values(data.errors)[0][0] : (data.title || "Greška"));
        } else {
            setError(data || "Greška pri dodavanju člana");
        }
    }
    };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>Dodavanje člana</h2>
          <button className="modal-close" onClick={onClose}>
            <FaTimes />
          </button>
        </div>

        <div className="modal-form">
          <label>*Broj članske karte:</label>
          <input data-testid="add-clan-broj-clanske-karte" name="BrojClanskeKarte" value={clan.BrojClanskeKarte} disabled />

          <label>*Ime i prezime:</label>
          <input data-testid="add-clan-ime" name="ImePrezime" value={clan.ImePrezime} onChange={handleChange} spellCheck={false} />

          <label>Email:</label>
          <input data-testid="add-clan-email" type="email" name="Email" value={clan.Email} onChange={handleChange} spellCheck={false}/>

          <label>*Telefon:</label>
          <input data-testid="add-clan-telefon" name="Telefon" value={clan.Telefon} onChange={handleChange} spellCheck={false}/>

          <label>Adresa:</label>
          <input data-testid="add-clan-adresa" name="Adresa" value={clan.Adresa} onChange={handleChange} spellCheck={false}/>

          <label>*Datum učlanjenja:</label>
          <input data-testid="add-clan-datum-uclanjenja" type="date" name="DatumUclanjenja" value={clan.DatumUclanjenja} onChange={handleChange} />

          <label>*Besplatna članarina:</label>
          <select data-testid="add-clan-besplatna-clanarina" name="BesplatnaClanarina" value={clan.BesplatnaClanarina} onChange={handleChange}>
            <option value="Ne">Ne</option>
            <option value="Da">Da</option>
          </select>
        </div>

        {error && (
          <div className="modal-error">
            <span>{error}</span>
            <button onClick={() => setError("")}>×</button>
          </div>
        )}

        <div className="modal-actions">
          <button data-testid="clanovi-save-btn" className="modal-confirm" onClick={handleSubmit} disabled={loading}>
            {loading ? "Slanje..." : "Sačuvaj"}
          </button>
        </div>
      </div>
    </div>
  );
}

export default AddClan;
