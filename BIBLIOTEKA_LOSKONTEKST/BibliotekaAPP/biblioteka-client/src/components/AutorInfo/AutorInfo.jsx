import "./AutorInfo.css";
import { formatDate } from "../../helper/Helper";

function AutorInfo({ autor, onClose }) {
  if (!autor) return null;

  return (
    <div className="autor-info-overlay" data-testid="autor-info-overlay" onClick={onClose}>
      <div className="autor-info" onClick={e => e.stopPropagation()}>
        <button className="autor-info-close" onClick={onClose}>×</button>
        <h2>{autor.imePrezime}</h2>
        <p><strong>Datum rođenja:</strong> {formatDate(autor.datumRodjenja)}</p>
        <p><strong>Datum smrti:</strong> {formatDate(autor.datumSmrti)}</p>
        <p><strong>Država rođenja:</strong> {autor.drzavaRodjenja}</p>
        <p><strong>Mesto rođenja:</strong> {autor.mestoRodjenja || "/"}</p>
        <p><strong>Biografija:</strong> {autor.biografija || "Nema informacija"}</p>
      </div>
    </div>
  );
}

export default AutorInfo;
