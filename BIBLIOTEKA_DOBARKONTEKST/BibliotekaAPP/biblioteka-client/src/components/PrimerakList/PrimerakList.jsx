import PrimerakCard from "../PrimerakCard/PrimerakCard";
import "./PrimerakList.css";

function PrimerakList({ primerci, onRefresh }) {
  return (
    <div className="primerci-grid">
      {primerci.map(p => (
        <PrimerakCard key={p.id} primerak={p} onRefresh={onRefresh}/>
      ))}
    </div>
  );
}

export default PrimerakList;
