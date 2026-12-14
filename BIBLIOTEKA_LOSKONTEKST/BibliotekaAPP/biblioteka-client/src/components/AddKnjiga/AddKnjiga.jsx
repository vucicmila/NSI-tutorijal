import { useState, useRef, useEffect } from "react";
import { FaTimes, FaImage } from "react-icons/fa";
import api from "../../api/api";
import "./AddKnjiga.css";

function AddKnjiga({ onClose, onSuccess }) {
  const [knjiga, setKnjiga] = useState({
    Naziv: "",
    ISBN: "",
    AutorIme: "",
    ZanrNaziv: "",
    Izdavac: "",
    GodinaIzdavanja: "",
    BrojStrana: "",
    Jezik: "",
    Opis: ""
  });

  const [selectedFile, setSelectedFile] = useState(null);
  const [previewImage, setPreviewImage] = useState(null);
  const [error, setError] = useState("");
  const [imageError, setImageError] = useState("");
  const [loading, setLoading] = useState(false);
  const [zanrovi, setZanrovi] = useState([]);
  const [loadingZanrovi, setLoadingZanrovi] = useState(true);

  const opisRef = useRef(null);

  useEffect(() => {
    const ta = opisRef.current;
    if (!ta) return;
    ta.style.height = "auto";
    ta.style.height = ta.scrollHeight + "px";
  }, [knjiga.Opis])
  
  useEffect(() => {
    const fetchZanrovi = async () => {
        try {
        setLoadingZanrovi(true);
        const res = await api.get("/Zanr/PreuzmiZanrove");
        setZanrovi(res.data);
        setLoadingZanrovi(false);
        } catch (err) {
        console.error("Greška pri preuzimanju žanrova:", err);
        setZanrovi([]);
        setLoadingZanrovi(false);
        }
    };

    fetchZanrovi();
  }, []);


  const handleChange = (e) => {
    const { name, value } = e.target;
    setKnjiga(prev => ({ ...prev, [name]: value }));
  };

  const handleImageChange = (e) => {
    const file = e.target.files[0];
    if (!file) return;

    const allowedTypes = ["image/jpeg", "image/png", "image/webp"];
    if (!allowedTypes.includes(file.type)) {
      setImageError("Dozvoljeni formati su JPG, JPEG, PNG, WEBP.");
      setSelectedFile(null);
      setPreviewImage(null);
      e.target.value = null;
      return;
    }

    setImageError("");
    setSelectedFile(file);
    setPreviewImage(URL.createObjectURL(file));
    e.target.value = null;
  };

  const handleSubmit = async () => {
    setError("");
    try {
      setLoading(true);

      const dto = {
        ...knjiga,
        ZanrNaziv: knjiga.ZanrNaziv === "" ? null : knjiga.ZanrNaziv,
        GodinaIzdavanja: Number(knjiga.GodinaIzdavanja),
        BrojStrana: Number(knjiga.BrojStrana) == "" ? null : knjiga.BrojStrana
      };
      const res = await api.post("/Knjiga/DodajKnjigu", dto);

      const knjigaId = res.data.knjigaID;

      if (selectedFile) {
        const formData = new FormData();
        formData.append("slika", selectedFile);

        await api.put(
          `/Knjiga/PromeniSliku/${knjigaId}`,
          formData,
          { headers: { "Content-Type": "multipart/form-data" } }
        );
      }

      setLoading(false);
      onSuccess?.(); 
      onClose();
    } catch (err) {
        setLoading(false);

        const msg =
            typeof err.response?.data === "string"
            ? err.response.data
            : err.response?.data?.title || "Greška pri dodavanju knjige";

        setError(msg);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>Dodavanje knjige</h2>
          <button className="modal-close" onClick={onClose}><FaTimes /></button>
        </div>

        <div className="modal-form">
          <label>*Naziv:</label>
          <input data-testid="add-knjiga-naziv" name="Naziv" value={knjiga.Naziv} onChange={handleChange} spellCheck={false}/>

          <label>*ISBN:</label>
          <input data-testid="add-knjiga-isbn" name="ISBN" value={knjiga.ISBN} onChange={handleChange} spellCheck={false}/>

          <label>*Autor:</label>
          <input data-testid="add-knjiga-autor" name="AutorIme" value={knjiga.AutorIme} onChange={handleChange} spellCheck={false}/>

          <label>*Žanr:</label>
          <select
            data-testid="add-knjiga-zanr"
            name="ZanrNaziv"
            value={knjiga.ZanrNaziv || ""}
            onChange={handleChange}
            disabled={loadingZanrovi}
          >
            <option value="">Izaberi</option> 
            {zanrovi.map(z => (
                <option key={z.id} value={z.naziv}>
                {z.naziv}
                </option>
            ))}
          </select>


          <label>Izdavač:</label>
          <input data-testid="add-knjiga-izdavac" name="Izdavac" value={knjiga.Izdavac} onChange={handleChange} spellCheck={false}/>

          <label>*Godina izdavanja:</label>
          <input data-testid="add-knjiga-godina-izdavanja" type="number" name="GodinaIzdavanja" value={knjiga.GodinaIzdavanja} onChange={handleChange} onWheel={e => e.target.blur()}/>

          <label>Broj strana:</label>
          <input data-testid="add-knjiga-broj-strana" type="number" name="BrojStrana" value={knjiga.BrojStrana} onChange={handleChange} onWheel={e => e.target.blur()}/>

          <label>*Jezik:</label>
          <input data-testid="add-knjiga-jezik" name="Jezik" value={knjiga.Jezik} onChange={handleChange} spellCheck={false}/>

          <label>Opis:</label>
          <textarea data-testid="add-knjiga-opis" ref={opisRef} name="Opis" value={knjiga.Opis} onChange={handleChange} rows={1} spellCheck={false} />

          <label>Slika:</label>
          <div className="image-upload-wrapper">
            <label className="image-upload-btn">
              <FaImage /> Izaberi sliku
              <input type="file" accept="image/*" hidden onChange={handleImageChange} />
            </label>
            {previewImage && (
              <img src={previewImage} alt="preview" className="image-preview" />
            )}
          </div>

          {imageError && (
            <div className="modal-error">
              <span>{imageError}</span>
              <button onClick={() => setImageError("")}>×</button>
            </div>
          )}

        </div>

        {error && (
          <div className="modal-error">
            <span>{error}</span>
            <button onClick={() => setError("")}>×</button>
          </div>
        )}

        <div className="modal-actions">
          <button data-testid="add-knjiga-confirm" className="modal-confirm" onClick={handleSubmit} disabled={loading}>
            Sačuvaj
          </button>
        </div>
      </div>
    </div>
  );
}

export default AddKnjiga;
