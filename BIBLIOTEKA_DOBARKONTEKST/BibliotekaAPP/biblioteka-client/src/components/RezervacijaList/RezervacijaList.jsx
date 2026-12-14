import RezervacijaCard from "../RezervacijaCard/RezervacijaCard";
import "./RezervacijaList.css";

function RezervacijaList({ rezervacije, onRefresh }) {
  return (
    <div className="rezervacije-grid">
      {rezervacije.map((r) => (
        <RezervacijaCard
          key={r.id}
          rezervacija={r}
          onRefresh={onRefresh}
        />
      ))}
    </div>
  );
}

export default RezervacijaList;
