import { useState, useRef, useEffect } from "react";
import { FaTimes } from "react-icons/fa";
import api from "../../api/api";
import AddIznajmljivanje from "../../components/AddIznajmljivanje/AddIznajmljivanje";
import "./ProveraClana.css";

function ProveraClana({ onClose, onSuccess, onNoPrekoracenja  }) {
  const [brojClanske, setBrojClanske] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [clan, setClan] = useState(null);

  const [prekoracena, setPrekoracena] = useState(null); 
  const [showAddIznajmljivanje, setShowAddIznajmljivanje] = useState(false);

  const inputRef = useRef(null);

  useEffect(() => {
    if (inputRef.current) inputRef.current.focus();
  }, []);

  const handleProvera = async () => {
    setError("");
    setPrekoracena(null);

    if (!brojClanske) {
        setError("Unesite broj članske karte!");
        return;
    }

    try {
        setLoading(true);

        const res = await api.get(
            `/Iznajmljivanje/ProveriClana/${brojClanske}`
        );

        setLoading(false);

        const data = Array.isArray(res.data) ? res.data : [];

        if (data.length === 0) {
          let clanData;

          try {
              const clanRes = await api.get(`/Clan/PreuzmiClana/${brojClanske}`);
              clanData = clanRes.data;
              setClan(clanData);
            } catch (err) {
              setError(err.response?.data || "Greška pri preuzimanju člana.");
              return;
            }

            onNoPrekoracenja?.(brojClanske, clanData);  
            onClose();            
            return;
        }

        setPrekoracena(data);

    } catch (err) {
        setLoading(false);
        setError(err.response?.data || "Greška pri proveri člana.");
    }
  };



  return (
    <div className="proveraclana-overlay" onClick={onClose}>
      <div className="proveraclana" onClick={e => e.stopPropagation()}>
        <div className="proveraclana-header">
          <h2>Provera člana</h2>
          <button className="proveraclana-close" onClick={onClose}>
            <FaTimes />
          </button>
        </div>

        <div className="proveraclana-form">
          <label>Broj članske karte:</label>
          <input
            data-testid="provera-clana-input"
            ref={inputRef}
            type="text"
            value={brojClanske}
            onChange={e => setBrojClanske(e.target.value.replace(/\D/, ""))} 
            spellCheck={false}
          />
        </div>

        {error && (
          <div className="proveraclana-error">
            <span>{error}</span>
            <button onClick={() => setError("")}>×</button>
          </div>
        )}

        <div className="proveraclana-actions">
          <button
            data-testid="provera-clana-btn"
            className="proveraclana-confirm"
            onClick={handleProvera}
            disabled={loading}
          >
            Proveri
          </button>
        </div>

            {Array.isArray(prekoracena) && prekoracena.length > 0 && (
            <>
                <div className="proveraclana-divider"></div>

                <div className="proveraclana-iznajmljivanja">
                <h3>Prekoračena iznajmljivanja:</h3>

                <div className="iznajmljivanje-header">
                    <span>Datum iznajmljivanja</span>
                    <span>Rok vraćanja</span>
                    <span>Naslov knjige</span>
                </div>

                {prekoracena.map(i => (
                    <div key={i.id} className="iznajmljivanje-row">
                    <span>{new Date(i.datumIznajmljivanja).toLocaleDateString()}</span>
                    <span>{new Date(i.rokZaVracanje).toLocaleDateString()}</span>
                    <span>{i.primerak?.knjigaNaziv || "Nepoznata knjiga"}</span>
                    </div>
                ))}
                </div>
            </>

            )}
      </div>

      {showAddIznajmljivanje && (
        <AddIznajmljivanje
          onClose={() => setShowAddIznajmljivanje(false)}
          onSuccess={() => {
            setShowAddIznajmljivanje(false);
            onSuccess?.();
          }}
        />
      )}
    </div>
  );
}

export default ProveraClana;
