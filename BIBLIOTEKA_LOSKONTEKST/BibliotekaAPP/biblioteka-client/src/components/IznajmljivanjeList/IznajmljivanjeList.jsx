import IznajmljivanjeCard from "../IznajmljivanjeCard/IznajmljivanjeCard";
import "./IznajmljivanjeList.css";

function IznajmljivanjeList({ iznajmljivanja, onRefresh }) {
  return (
    <div className="iznajmljivanja-grid">
      {iznajmljivanja.map(i => (
        <IznajmljivanjeCard
          key={i.id}
          iznajmljivanje={i}
          onRefresh={onRefresh}
        />
      ))}
    </div>
  );
}

export default IznajmljivanjeList;
