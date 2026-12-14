import { useState } from "react";
import { useNavigate } from "react-router-dom";
import SearchBar from "../SearchBar/SearchBar";
import Login from "../Login/Login";
import { FaUserCircle } from "react-icons/fa";
import "./Header.css";

function Header({
  setKnjige,
  setZanrovi,
  setPretrazeno,
  ulogovaniBibliotekar,
  setUlogovaniBibliotekar,
  SearchComponent,
  searchProps,   
  onAddZanr
}) {
  const [loginOpen, setLoginOpen] = useState(false);
  const navigate = useNavigate();

  const handleLogout = () => {
    localStorage.removeItem("bibliotekar");
    setUlogovaniBibliotekar(null);
     navigate("/", { replace: true });
  };

  return (
    <>
      <header className="header">
        {SearchComponent && (
        <SearchComponent {...searchProps} />
      )}

              
        {!ulogovaniBibliotekar ? (
          <button data-testid="login-btn" className="login-btn" onClick={() => setLoginOpen(true)}>
            Log in
          </button>
        ) : (
          <div className="header-user">
            <FaUserCircle className="user-icon" />
            <span data-testid="user-name">
              {ulogovaniBibliotekar.imePrezime}
            </span>
            <button data-testid="logout-btn" className="logout-btn" onClick={handleLogout}>
              Log out
            </button>
          </div>
        )}
      </header>

      {loginOpen && (
        <Login
          onClose={() => setLoginOpen(false)}
          onLoginSuccess={setUlogovaniBibliotekar}
        />
      )}
    </>
  );
}


export default Header;

