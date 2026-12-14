import AutorCard from "../AutorCard/AutorCard";
import "./AutorList.css";

function AutorList({ autori, onRefresh }) {
  return (
    <div className="autori-grid">
      {autori.map(a => (
        <AutorCard key={a.imePrezime} autor={a} onRefresh={onRefresh} />
      ))}
    </div>
  );
}

export default AutorList;
