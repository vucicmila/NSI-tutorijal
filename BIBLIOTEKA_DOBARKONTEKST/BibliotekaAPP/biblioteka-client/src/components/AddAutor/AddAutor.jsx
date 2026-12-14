import { useState, useRef, useEffect } from "react";
import { FaTimes } from "react-icons/fa";
import api from "../../api/api";
import "./AddAutor.css";

function AddAutor({ onClose, onSuccess }) {
  const [autor, setAutor] = useState({
    ImePrezime: "",
    DrzavaRodjenja: "",
    MestoRodjenja: "",
    Biografija: "",
    DatumRodjenja: "",
    DatumSmrti: ""
  });

  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const bioRef = useRef(null); 

  const handleChange = (e) => {
    const { name, value } = e.target;
    setAutor(prev => ({ ...prev, [name]: value }));
  };

 
  useEffect(() => {
    const ta = bioRef.current;
    if (!ta) return;
    ta.style.height = "auto";
    ta.style.height = ta.scrollHeight + "px";
  }, [autor.Biografija]);

  const handleSubmit = async () => {
    setError("");
    try {
      setLoading(true);

      await api.post("/Autor/DodajAutora", {
        ...autor,
        DatumRodjenja: autor.DatumRodjenja
          ? new Date(autor.DatumRodjenja).toISOString()
          : null,
        DatumSmrti: autor.DatumSmrti
          ? new Date(autor.DatumSmrti).toISOString()
          : null,
        MestoRodjenja: autor.MestoRodjenja == "" ? null : autor.MestoRodjenja,
        Biografija: autor.Biografija == "" ? null : autor.Biografija
      });

      setLoading(false);
      onSuccess?.();   
      onClose();     
    } catch (err) {
      setLoading(false);
      setError(err.response?.data || "Greška pri dodavanju autora");
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>Dodavanje autora</h2>
          <button className="modal-close" onClick={onClose}>
            <FaTimes />
          </button>
        </div>

        <div className="modal-form">
          <label>*Ime i prezime:</label>
          <input data-testid="add-autor-ime" name="ImePrezime" value={autor.ImePrezime} onChange={handleChange} spellCheck={false}/>

          <label>*Država rođenja:</label>
          <input data-testid="add-autor-drzava" name="DrzavaRodjenja" value={autor.DrzavaRodjenja} onChange={handleChange} spellCheck={false}/>

          <label>Mesto rođenja:</label>
          <input data-testid="add-autor-mesto" name="MestoRodjenja" value={autor.MestoRodjenja} onChange={handleChange} spellCheck={false}/>

          <label>*Datum rođenja:</label>
          <input data-testid="add-autor-datum-rodjenja" type="date" name="DatumRodjenja" value={autor.DatumRodjenja} onChange={handleChange} />

          <label>Datum smrti:</label>
          <input data-testid="add-autor-datum-smrti" type="date" name="DatumSmrti" value={autor.DatumSmrti} onChange={handleChange} />

          <label>Biografija:</label>
          <textarea
            data-testid="add-autor-biografija"
            ref={bioRef}
            name="Biografija"
            value={autor.Biografija}
            onChange={handleChange}
            rows={1}
            spellCheck={false}
          />
        </div>

        {error && (
          <div className="modal-error">
            <span>{error}</span>
            <button onClick={() => setError("")}>×</button>
          </div>
        )}

        <div className="modal-actions">
          <button data-testid="add-autor-save" className="modal-confirm" onClick={handleSubmit} disabled={loading}>
            Sačuvaj
          </button>
        </div>
      </div>
    </div>
  );
}

export default AddAutor;
