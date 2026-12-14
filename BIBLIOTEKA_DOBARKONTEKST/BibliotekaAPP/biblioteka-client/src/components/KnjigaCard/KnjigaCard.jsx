import { useState, useRef, useEffect } from "react";
import { FaEdit, FaCheck, FaTimes, FaTrash, FaImage } from "react-icons/fa";
import api from "../../api/api";
import ConfirmDelete from "../ConfirmDelete/ConfirmDelete";
import "./KnjigaCard.css";

const STATUS_MAP = {
  0: { label: "Dostupno", className: "dostupno" },
  1: { label: "Iznajmljeno", className: "iznajmljeno" },
  2: { label: "Restauracija", className: "restauracija" },
  3: { label: "Rezervisano", className: "rezervisano" }
};


function KnjigaCard({ knjiga, onRefresh }) {
  const [isEditing, setIsEditing] = useState(false);
  const [error, setError] = useState("");
  const [showConfirm, setShowConfirm] = useState(false);
  const [previewImage, setPreviewImage] = useState(null);
  const [selectedFile, setSelectedFile] = useState(null);
  const [imageError, setImageError] = useState("");
  const [imageVersion, setImageVersion] = useState(Date.now());

  const [zanrovi, setZanrovi] = useState([]);
  const [loadingZanrovi, setLoadingZanrovi] = useState(false);

  const [naziv, setNaziv] = useState(knjiga.naziv);
  const [isbn, setIsbn] = useState(knjiga.isbn);
  const [autor, setAutor] = useState(knjiga.autor?.imePrezime || "");
  const [zanr, setZanr] = useState(knjiga.zanr?.naziv || "");
  const [izdavac, setIzdavac] = useState(knjiga.izdavac || "");
  const [godina, setGodina] = useState(knjiga.godinaIzdavanja);
  const [brojStrana, setBrojStrana] = useState(knjiga.brojStrana);
  const [jezik, setJezik] = useState(knjiga.jezik);
  const [opis, setOpis] = useState(knjiga.opis || "");
  const [slikaUrl, setSlikaUrl] = useState(knjiga.slika);

  const startEditing = () => {
    setIsEditing(true);
    setError("");
  };

  const cancelEditing = () => {
    setIsEditing(false);
    setError("");
    setNaziv(knjiga.naziv);
    setIsbn(knjiga.isbn);
    setAutor(knjiga.autor?.imePrezime || "");
    setZanr(knjiga.zanr?.naziv || "");
    setIzdavac(knjiga.izdavac || "");
    setGodina(knjiga.godinaIzdavanja);
    setBrojStrana(knjiga.brojStrana);
    setJezik(knjiga.jezik);
    setOpis(knjiga.opis || "");
    setPreviewImage(null);
    setSelectedFile(null);
    setImageError("");

  };

  const saveChanges = async () => {
    try {
        const dto = {
        Naziv: naziv == "" ? "" : naziv,
        ISBN: isbn == "" ? "" : isbn,
        AutorIme: autor == "" ? "" : autor,
        ZanrNaziv: zanr == "" ? "" : zanr,
        Izdavac: izdavac == "" ? "" : izdavac,
        GodinaIzdavanja: godina == "" ? null : godina,
        BrojStrana: brojStrana == "" ? null : brojStrana,
        Jezik: jezik == "" ? "" : jezik,
        Opis: opis == "" ? "" : opis
        };

        await api.put(`/Knjiga/PromeniKnjigu/${knjiga.isbn}`, dto);

        if (selectedFile) {
            const formData = new FormData();
            formData.append("slika", selectedFile);

            const res = await api.put(
                `/Knjiga/PromeniSliku/${knjiga.id}`,
                formData,
                { headers: { "Content-Type": "multipart/form-data" } }
            );

            if (res.data?.slika) {
                setSlikaUrl(res.data.slika);
                setImageVersion(Date.now());
            }

        }

        setIsEditing(false);
        setSelectedFile(null);
        setPreviewImage(null);
        setImageError("");
        setError("");

        if (onRefresh) onRefresh();
    } catch (err) {
        setError(err.response?.data || "Greška pri čuvanju izmene");
    }
  };

  const deleteKnjiga = async () => {
    try {
        await api.delete(`/Knjiga/IzbrisiKnjigu/${knjiga.isbn}`);
        setShowConfirm(false);
        if (onRefresh) onRefresh();
    } catch (err) {
        setError(err.response?.data || "Greška pri brisanju knjige");
        setShowConfirm(false);
    }
    };

  const closeError = () => {
    setError("");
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


  const opisRef = useRef(null);

  useEffect(() => {
    if (!isEditing) return;

    const ta = opisRef.current;
    if (!ta) return;

    ta.style.height = "auto";
    ta.style.height = ta.scrollHeight + "px";
    }, [opis, isEditing]);

  useEffect(() => {
    setNaziv(knjiga.naziv);
    setIsbn(knjiga.isbn);
    setAutor(knjiga.autor?.imePrezime || "");
    setZanr(knjiga.zanr?.naziv || "");
    setIzdavac(knjiga.izdavac || "");
    setGodina(knjiga.godinaIzdavanja);
    setBrojStrana(knjiga.brojStrana);
    setJezik(knjiga.jezik);
    setOpis(knjiga.opis || "");
  }, [knjiga]);

  useEffect(() => {
    return () => {
        if (previewImage) {
        URL.revokeObjectURL(previewImage);
        }
    };
  }, [previewImage]);

  useEffect(() => {
    setSlikaUrl(knjiga.slika);
  }, [knjiga.slika]);


  useEffect(() => {
    if (!isEditing) return;

    const fetchZanrovi = async () => {
        try {
        setLoadingZanrovi(true);
        const res = await api.get("/Zanr/PreuzmiZanrove");
        setZanrovi(res.data);
        } catch (err) {
        console.error("Greška pri preuzimanju žanrova:", err);
        setZanrovi([]);
        } finally {
        setLoadingZanrovi(false);
        }
    };

    fetchZanrovi();
  }, [isEditing]);


  return (
    <div className="knjigacard-container">

        <div className="knjigacard-top">
           <div className="knjigacard-image-wrapper">
                <img
                    src={
                        previewImage
                        ? previewImage
                        : slikaUrl
                            ? `http://localhost:5016${slikaUrl}?v=${imageVersion}`
                            : "/no-image.png"   
                    }
                    alt={naziv}
                    className="knjigacard-image"
                    />


                {isEditing && (
                    <label className="image-edit-btn" title="Promeni sliku">
                    <FaImage size={20} />
                    <input
                        type="file"
                        accept="image/*"
                        hidden
                        onChange={handleImageChange}
                    />
                    </label>
                )}

                {imageError && (
                    <div className="knjigacard-error">
                        <span>{imageError}</span>
                        <button
                        className="knjigacard-error-close"
                        onClick={() => setImageError("")}
                        >
                        ×
                        </button>
                    </div>
                )}

            </div>


            <div className="knjigacard-content">
            <div className="knjigacard-header">
                <input
                    data-testid={`edit-knjiga-naziv-${knjiga.isbn}`}
                    className={`knjigacard-title ${isEditing ? "editing" : ""}`}
                    value={naziv}
                    readOnly={!isEditing}
                    onChange={e => setNaziv(e.target.value)}
                    spellCheck={false}
                />

                <div className="knjigacard-actions">
                {!isEditing ? (
                    <>
                        <button data-testid={`edit-knjiga-btn-${knjiga.isbn}`} className="knjigacard-btn" onClick={startEditing}>
                        <FaEdit />
                        </button>
                        <button
                            data-testid={`delete-knjiga-btn-${knjiga.isbn}`}
                            className="knjigacard-btn cancel"
                            onClick={() => setShowConfirm(true)}
                        >
                        <FaTrash />
                        </button>
                    </>
                    ) : (
                    <>
                        <button data-testid={`save-knjiga-btn-${knjiga.isbn}`} className="knjigacard-btn" onClick={saveChanges}>
                        <FaCheck />
                        </button>
                        <button data-testid={`cancel-knjiga-btn-${knjiga.isbn}`} className="knjigacard-btn cancel" onClick={cancelEditing}>
                        <FaTimes />
                        </button>
                    </>
                    )}
                </div>
            </div>

            <div className="knjigacard-fields">
                <Field testid="edit-knjiga-isbn" label="ISBN" value={isbn} setValue={setIsbn} isEditing={isEditing} />
                <Field testid="edit-knjiga-autor" label="Autor" value={autor} setValue={setAutor} isEditing={isEditing} />
                <div className="field">
                    <label>Žanr:</label>

                    {!isEditing ? (
                        <span className="readonly-text">{zanr || "/"}</span>
                    ) : (
                        <select
                            data-testid="edit-knjiga-zanr"
                            value={zanr || ""}
                            onChange={e => setZanr(e.target.value)}
                            disabled={loadingZanrovi}
                        >
                        <option value="">Izaberi</option>

                        {zanrovi.map(z => (
                            <option key={z.id} value={z.naziv}>
                            {z.naziv}
                            </option>
                        ))}
                        </select>
                    )}
                </div>

                <Field testid="edit-knjiga-izdavac" label="Izdavač" value={izdavac} setValue={setIzdavac} isEditing={isEditing} />
                <div className="field">
                    <label>Godina izdavanja:</label>
                    {!isEditing ? (
                        <span className="readonly-text">
                        {godina ? `${godina}.` : "/"}
                        </span>
                    ) : (
                        <input
                            data-testid="edit-knjiga-godina-izdavanja"
                            type="number"
                            value={godina || ""}
                            onChange={e => setGodina(e.target.value)}
                            onWheel={e => e.target.blur()}
                            spellCheck={false}
                        />
                    )}
                    </div>
                <Field testid="edit-knjiga-broj-strana" label="Broj strana" value={brojStrana} setValue={setBrojStrana} isEditing={isEditing} type="number" />
                <Field testid="edit-knjiga-jezik" label="Jezik" value={jezik} setValue={setJezik} isEditing={isEditing} />
            </div>
            </div>
        </div>

        <div className="knjigacard-opis field opis">
            <label>Opis:</label>
            {!isEditing ? (
            <span className="readonly-text">{opis || "/"}</span>
            ) : (
            <textarea
                data-testid="edit-knjiga-opis"
                ref={opisRef}
                value={opis}
                onChange={e => setOpis(e.target.value)}
                rows={1}
                spellCheck={false}
            />

            )}
        </div>

        {knjiga.primerci && (
            <div data-testid={`knjiga-primerci-${knjiga.isbn}`} className="knjigacard-primerci">
                <h4>Primerci (Inventarski broj — Status):</h4>

                {knjiga.primerci.length === 0 ? (
                <p className="no-primerci">Nema primeraka.</p>
                ) : (
                <ul>
                    {knjiga.primerci.map(p => {
                    const s = STATUS_MAP[p.status];
                    return (
                        <li key={p.id}>
                        <strong>{p.inventarskiBroj}</strong> —{" "}
                        <span className={`status status-${s?.className}`}>
                            {s?.label || "Nepoznat status"}
                        </span>
                        </li>
                    );
                    })}
                </ul>
                )}
            </div>
        )}



        {error && (
            <div className="knjigacard-error">
                <span>{error}</span>
                <button
                className="knjigacard-error-close"
                onClick={closeError}
                >
                ×
                </button>
            </div>
        )}

        {showConfirm && (
            <ConfirmDelete
                message={`Da li ste sigurni da želite da obrišete knjigu "${naziv}"?`}
                onConfirm={deleteKnjiga}
                onCancel={() => setShowConfirm(false)}
            />
        )}

        </div>

  );
}

function Field({ testid, label, value, setValue, isEditing, type = "text" }) {
  return (
    <div className="field">
      <label>{label}:</label>
      {!isEditing ? (
        <span className="readonly-text">{value || "/"}</span>
      ) : (
        <input
          data-testid={testid}
          type={type}
          value={value || ""}
          onChange={e => setValue(e.target.value)}
          onWheel={e => e.target.blur()}
          spellCheck={false}
        />
      )}
    </div>
  );
}

export default KnjigaCard;
