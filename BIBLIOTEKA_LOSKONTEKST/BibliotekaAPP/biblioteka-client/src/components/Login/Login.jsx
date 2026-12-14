import { useState } from "react";
import api from "../../api/api";
import "./Login.css";

function Login({ onClose, onLoginSuccess }) {
  const [jbr, setJbr] = useState("");
  const [lozinka, setLozinka] = useState("");
  const [poruka, setPoruka] = useState("");

  const handleSubmit = async (e) => {
    e.preventDefault();
    setPoruka("");

    if (!jbr || !lozinka) {
      setPoruka("Morate popuniti sva polja!");
      return;
    }

    const jbrInt = parseInt(jbr, 10);
    if (isNaN(jbrInt)) {
      setPoruka("Pogrešan JBR ili lozinka!");
      return;
    }

    try {
      const res = await api.post("/Bibliotekar/ProveriBibliotekara", {
        jbr: jbrInt,
        lozinka: lozinka
      });

      const bibliotekar = {
        jbr: jbrInt,
        imePrezime: res.data.imePrezime
      };

      localStorage.setItem("bibliotekar", JSON.stringify(bibliotekar));
      onLoginSuccess(bibliotekar);
      onClose();

    } catch (err) {
      setPoruka("Pogrešan JBR ili lozinka!");
    }
  };

 
  return (
    <div data-testid="login-modal" className="login-overlay" onClick={onClose}>
      <div className="login-modal" onClick={(e) => e.stopPropagation()}>
        <button className="login-close" onClick={onClose}>×</button>

        <h2>Prijava bibliotekara</h2>

        <form onSubmit={handleSubmit}>
          <label>JBR bibliotekara</label>
          <input
            data-testid="login-jbr"
            type="text"
            value={jbr}
            onChange={(e) => setJbr(e.target.value)}
            spellCheck = {false}
          />

          <label>Lozinka</label>
          <input
            data-testid="login-lozinka"
            type="password"
            value={lozinka}
            onChange={(e) => setLozinka(e.target.value)}
            spellCheck = {false}
          />

          {poruka && <p data-testid="login-error" className="login-error">{poruka}</p>}

          <button data-testid="login-submit" type="submit" className="login-submit">
            Prijavi se
          </button>
        </form>
      </div>
    </div>
  );
}

export default Login;


