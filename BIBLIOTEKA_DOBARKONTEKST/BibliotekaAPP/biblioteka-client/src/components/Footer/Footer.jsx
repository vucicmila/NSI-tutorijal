import { useEffect, useState, useRef } from "react";
import api from "../../api/api";
import {FaEdit,FaCheck,FaTimes} from "react-icons/fa";
import "./Footer.css";

function Footer({ ulogovaniBibliotekar }) {
  const [info, setInfo] = useState(null);
  const [editMode, setEditMode] = useState(false);
  const [editInfo, setEditInfo] = useState({});
  const inputRefs = useRef([]);
  const saveButtonRef = useRef(null);

  useEffect(() => {
    api.get("/BibliotekaInfo/PreuzmiInfo")
       .then(res => setInfo(res.data))
       .catch(err => console.error(err));
  }, []);

  if (!info) return null;

  const handleEdit = () => {
    setEditInfo(info);
    setEditMode(true);
    setTimeout(() => {
      inputRefs.current[0]?.focus();
      const val = inputRefs.current[0]?.value;
      inputRefs.current[0].setSelectionRange(val.length, val.length);
    }, 0);
  };

  const handleCancel = () => {
    setEditMode(false);
  };

  const handleSave = async (e) => {
    try {
      const res = await api.put("/BibliotekaInfo/IzmeniFooterInfo", editInfo);
      setInfo(res.data);
      setEditMode(false);
     saveButtonRef.current?.blur();
    } catch (err) {
      console.error(err);
    }
  };

  const handleChange = (field, value) => {
    setEditInfo(prev => ({ ...prev, [field]: value }));
  };

  return (
    <footer className="footer">
      {["radnoVreme", "adresa", "telefon", "email"].map((field, idx) => (
        <input
          data-testid={`footer-${field}`}
          key={field}
          ref={el => inputRefs.current[idx] = el}
          className="footer-input"
          value={editMode ? editInfo[field] : info[field]}
          readOnly={!editMode}
          onChange={e => handleChange(field, e.target.value)}
          spellCheck={false}
        />
      ))}

      {ulogovaniBibliotekar && (
        <div className="footer-actions">
          {!editMode ? (
            <button data-testid="footer-edit-btn" onClick={handleEdit} title="Izmeni">
              <FaEdit />
            </button>
          ) : (
            <>
              <button data-testid="footer-save-btn" ref={saveButtonRef} onClick={handleSave} title="Sačuvaj">
                <FaCheck />
              </button>
              <button data-testid="footer-cancel-btn" onClick={handleCancel} title="Otkaži">
                <FaTimes />
              </button>
            </>
          )}
        </div>
      )}
    </footer>
  );
}

export default Footer;
