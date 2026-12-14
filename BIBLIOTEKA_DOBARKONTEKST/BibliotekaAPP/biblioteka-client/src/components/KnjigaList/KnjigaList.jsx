import KnjigaCard from "../KnjigaCard/KnjigaCard";
import "./KnjigaList.css";

function KnjigaList({ knjige, onRefresh }) {
  return (
    <div className="knjige-grid">
      {knjige.map(k => (
        <KnjigaCard key={k.id} knjiga={k} onRefresh={onRefresh} />
      ))}
    </div>
  );
}

export default KnjigaList;
