import BibliotekarCard from "../BibliotekarCard/BibliotekarCard";
import "./BibliotekarList.css";

function BibliotekarList({ bibliotekari, ulogovaniBibliotekar, onRefresh }) {

  return (
    <div className="bibliotekari-grid">
      {bibliotekari.map(b => (
        <BibliotekarCard
          key={b.jbr}
          bibliotekar={b}
          ulogovaniBibliotekar={ulogovaniBibliotekar}
          onRefresh={onRefresh}
        />
      ))}
    </div>
  );
}

export default BibliotekarList;
