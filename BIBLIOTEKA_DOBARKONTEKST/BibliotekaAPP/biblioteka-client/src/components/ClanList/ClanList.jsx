import ClanCard from "../ClanCard/ClanCard";
import "./ClanList.css";

function ClanList({ clanovi, onRefresh }) {
  return (
    <div className="clanovi-grid">
      {clanovi.map(c => (
        <ClanCard
          key={c.brojClanskeKarte}
          clan={c}
          onRefresh={onRefresh}
        />
      ))}
    </div>
  );
}

export default ClanList;
