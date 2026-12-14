import { useState, useRef, useEffect } from "react";
import { FaTimes, FaEye, FaEyeSlash } from "react-icons/fa";
import api from "../../api/api";
import "./AddBibliotekar.css";

function AddBibliotekar({ onClose, onSuccess }) {
  const [bibliotekar, setBibliotekar] = useState({
    JBR: "",
    ImePrezime: "",
    JMBG: "",
    DatumRodjenja: "",
    Pol: "",
    Grad: "",
    Adresa: "",
    DatumZaposljenja: "",
    TrenutnoZaposljen: "Da",
    Plata: "",
    Telefon: "",
    Email: "",
    Lozinka: "",
  });

  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);

  const inputRef = useRef(null);

  useEffect(() => {
  if (inputRef.current) inputRef.current.focus();

  const fetchNajveciJBR = async () => {
    try {
      const res = await api.get("/Bibliotekar/NajveciJBR");
      const noviJBR = res.data + 1; 
      setBibliotekar(prev => ({ ...prev, JBR: noviJBR }));
    } catch (err) {
      console.error("Greška pri dobijanju najvećeg JBR-a:", err);
    }
  };

  fetchNajveciJBR();
}, []);

  useEffect(() => {
    if (inputRef.current) inputRef.current.focus();
  }, []);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setBibliotekar({ ...bibliotekar, [name]: value });
  };

  const togglePassword = () => {
    setShowPassword(prev => !prev);
    };

    const validationMessages = {
        bibliotekar: "Podaci o bibliotekaru nisu ispravno uneti.",
        JBR: "JBR je obavezan ili već postoji.",
        ImePrezime: "Ime i prezime je obavezno.",
        JMBG: "JMBG mora imati tačno 13 cifara.",
        DatumRodjenja: "Datum rođenja je obavezan.",
        Pol: "Pol mora biti M ili Ž.",
        Grad: "Grad je obavezan.",
        Adresa: "Adresa je obavezna.",
        DatumZaposljenja: "Datum zapošljenja je obavezan.",
        TrenutnoZaposljen: "Status zaposlenja mora biti Da ili Ne.",
        Plata: "Plata mora biti veća od 0.",
        Telefon: "Telefon mora imati 9 ili 10 cifara.",
        Email: "Email nije validan ili je već u upotrebi.",
        Lozinka: "Lozinka mora imati najmanje 3 karaktera."
    };

  const handleSubmit = async () => {
    setError("");

    try {
      setLoading(true);
      await api.post("/Bibliotekar/DodajBibliotekara", bibliotekar);
      setLoading(false);
      onSuccess?.();
      onClose();
    } catch (err) {
        setLoading(false);

        let message = "Greška pri dodavanju bibliotekara";

        const data = err.response?.data;

        if (typeof data === "string") {
            message = data;
        }
        else if (data?.errors) {
            const firstKey = Object.keys(data.errors)[0];
            message =
            validationMessages[firstKey] ||
            data.errors[firstKey][0]; 
        }

        setError(message);
        }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>Dodavanje bibliotekara</h2>
          <button className="modal-close" onClick={onClose}>
            <FaTimes />
          </button>
        </div>

        <div className="modal-form">
          <label>*JBR:</label>
          <input
            data-testid="add-bibliotekar-jbr"
            ref={inputRef}
            type="number"
            name="JBR"
            value={bibliotekar.JBR}
            disabled
          />

          <label>*Ime i prezime:</label>
          <input
            data-testid="add-bibliotekar-ime"
            type="text"
            name="ImePrezime"
            value={bibliotekar.ImePrezime}
            onChange={handleChange}
            spellCheck={false}
          />

          <label>*JMBG:</label>
          <input
            data-testid="add-bibliotekar-jmbg"
            type="text"
            name="JMBG"
            value={bibliotekar.JMBG}
            onChange={handleChange}
            spellCheck={false}
          />

          <label>*Datum rođenja:</label>
          <input
            data-testid="add-bibliotekar-datum-rodjenja"
            type="date"
            name="DatumRodjenja"
            value={bibliotekar.DatumRodjenja}
            onChange={handleChange}
          />

          <label>*Pol:</label>
          <select data-testid="add-bibliotekar-pol" name="Pol" value={bibliotekar.Pol} onChange={handleChange}>
            <option value="">Izaberi</option>
            <option value="M">M</option>
            <option value="Ž">Ž</option>
          </select>

          <label>*Grad:</label>
          <input
            data-testid="add-bibliotekar-grad"
            type="text"
            name="Grad"
            value={bibliotekar.Grad}
            onChange={handleChange}
            spellCheck={false}
          />

          <label>*Adresa:</label>
          <input
            data-testid="add-bibliotekar-adresa"
            type="text"
            name="Adresa"
            value={bibliotekar.Adresa}
            onChange={handleChange}
            spellCheck={false}
          />

          <label>*Datum zapošljenja:</label>
          <input
            data-testid="add-bibliotekar-datum-zaposljenja"
            type="date"
            name="DatumZaposljenja"
            value={bibliotekar.DatumZaposljenja}
            onChange={handleChange}
          />

          <label>*Trenutno zapošljen:</label>
          <select
            data-testid="add-bibliotekar-trenutno-zaposljen"
            name="TrenutnoZaposljen"
            value={bibliotekar.TrenutnoZaposljen}
            onChange={handleChange}
          >
            <option value="Da">Da</option>
            <option value="Ne">Ne</option>
          </select>

          <label>*Plata:</label>
          <input
            data-testid="add-bibliotekar-plata"
            type="number"
            name="Plata"
            value={bibliotekar.Plata}
            onChange={handleChange}
            onWheel={e => e.target.blur()}
            spellCheck={false}
          />

          <label>*Telefon:</label>
          <input
            data-testid="add-bibliotekar-telefon"
            type="text"
            name="Telefon"
            value={bibliotekar.Telefon}
            onChange={handleChange}
            spellCheck={false}
          />

          <label>*Email:</label>
          <input
            data-testid="add-bibliotekar-email"
            type="email"
            name="Email"
            value={bibliotekar.Email}
            onChange={handleChange}
            spellCheck={false}
          />

          <label>*Lozinka:</label>
            <div className="password-field">
            <input
                data-testid="add-bibliotekar-lozinka"
                type={showPassword ? "text" : "password"}
                name="Lozinka"
                value={bibliotekar.Lozinka}
                onChange={handleChange}
                spellCheck={false}
            />
            <button
                type="button"
                className="password-toggle-btn"
                onClick={togglePassword}
                tabIndex={-1}
            >
                {showPassword ? <FaEyeSlash /> : <FaEye />}
            </button>
            </div>
        </div>

        {error && (
          <div className="modal-error">
            <span>{error}</span>
            <button onClick={() => setError("")}>×</button>
          </div>
        )}

        <div className="modal-actions">
          <button
            data-testid="add-bibliotekar-save"
            className="modal-confirm"
            onClick={handleSubmit}
            disabled={loading}
          >
            Sačuvaj
          </button>
        </div>
      </div>
    </div>
  );
}

export default AddBibliotekar;
