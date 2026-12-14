import ZanrCard from "../ZanrCard/ZanrCard";

import "./ZanrList.css";

function ZanrList({ zanrovi, onRefresh }) {
  if (!Array.isArray(zanrovi) || zanrovi.length === 0) {
    return <p className="no-results">Nema rezultata za datu pretragu.</p>;
  }    
  return (
    <div className="zanrovi-grid">
      {zanrovi.map(z => (
        <ZanrCard
          key={z.id}
          zanr={z}
          onRefresh={onRefresh}
        />
      ))}
    </div>
  );
}

export default ZanrList;
