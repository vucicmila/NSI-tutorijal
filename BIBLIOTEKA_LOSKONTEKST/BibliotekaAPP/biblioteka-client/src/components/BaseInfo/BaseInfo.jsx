import React, { useEffect, useRef, useState } from "react";
import api from "../../api/api";
import { FaEdit, FaCheck, FaTimes, FaImage } from "react-icons/fa";
import "./BaseInfo.css";
import ImageFormatError from "../ImageFormatError/ImageFormatError";


function BaseInfo({ className, ulogovaniBibliotekar }) {
  const [info, setInfo] = useState(null);
  const [editMode, setEditMode] = useState(false);
  const [editInfo, setEditInfo] = useState({});
  const titleRef = useRef(null);
  const textareaRef = useRef(null);
  const saveButtonRef = useRef(null);

  const [previewImage, setPreviewImage] = useState(null);
  const [selectedFile, setSelectedFile] = useState(null);
  const [imageError, setImageError] = useState(""); 
  const [showImageErrorModal, setShowImageError] = useState(false);



  useEffect(() => {
    api.get("/BibliotekaInfo/PreuzmiInfo")
      .then(res => setInfo(res.data))
      .catch(err => console.error(err));
  }, []);

  useEffect(() => {
    const ta = textareaRef.current;
    if (!ta) return;

    ta.style.height = "auto";
    ta.style.height = ta.scrollHeight + "px";
  }, [info, editInfo, editMode]);

  if (!info) return null;

  const handleEdit = () => {
    setEditInfo(info);
    setEditMode(true);

    setTimeout(() => {
      titleRef.current?.focus();
      const val = titleRef.current?.value;
      titleRef.current?.setSelectionRange(val.length, val.length);
    }, 0);
  };

  const handleCancel = () => {
    setEditMode(false);
    setEditInfo({});
    setPreviewImage(null);
    setSelectedFile(null);
  };


  const handleSave = async () => {
    if (imageError) {
      setShowImageError(true);
      return;
    }

    try {
      const formData = new FormData();
      formData.append("Naziv", editInfo.naziv);
      formData.append("Opis", editInfo.opis);

      if (selectedFile) {
        formData.append("Slika", selectedFile);
      }

      const res = await api.put(
        "/BibliotekaInfo/IzmeniOsnovniInfo",
        formData
      );

      setInfo({
        ...res.data,
        slikaUrl: res.data.slikaUrl + "?v=" + Date.now()
      });

      setEditMode(false);
      setPreviewImage(null);
      setSelectedFile(null);
      setImageError("");
      saveButtonRef.current?.blur();
    } catch (err) {
      console.error(err);
    }
  };


  const handleChange = (field, value) => {
    setEditInfo(prev => ({ ...prev, [field]: value }));
  };

 const handleImageChange = (e) => {
  const file = e.target.files[0];
  if (!file) return;

  const allowedTypes = ["image/jpeg", "image/png", "image/webp"];

  if (!allowedTypes.includes(file.type)) {
    setImageError(
      "Molimo izaberite odgovarajući format. Dozvoljeni formati su: JPG, JPEG, PNG, WEBP."
    );
    setShowImageError(true);
    setSelectedFile(null);
    setPreviewImage(null);
    e.target.value = null;
    return;
  }

  setImageError("");
  setShowImageError(false);
  setSelectedFile(file);
  setPreviewImage(URL.createObjectURL(file));

  e.target.value = null;
};


  return (
    <div className={className ? className : "baseinfo-wrapper"}>
      <div className="baseinfo-container">
        <div className="baseinfo-image-wrapper">
          <img
            src={
              previewImage
                ? previewImage
                : `http://localhost:5016${info.slikaUrl}`
            }
            alt={info.naziv}
            className="baseinfo-image"
          />

          {editMode && (
            <>
              <label className="image-edit-btn" title="Promeni sliku">
                <FaImage size={24} />
                <input
                  type="file"
                  accept="image/*"
                  hidden
                  onChange={handleImageChange}
                />
              </label>
            </>
          )}
        </div>


        <div className="baseinfo-text">
          {ulogovaniBibliotekar && (
            <div className="baseinfo-actions">
              {!editMode ? (
                <button data-testid="baseinfo-edit-btn" onClick={handleEdit} title="Izmeni">
                  <FaEdit />
                </button>
              ) : (
                <>
                  <button data-testid="baseinfo-save-btn" ref={saveButtonRef} onClick={handleSave} title="Sačuvaj">
                    <FaCheck />
                  </button>
                  <button data-testid="baseinfo-cancel-btn" onClick={handleCancel} title="Otkaži">
                    <FaTimes />
                  </button>
                </>
              )}
            </div>
          )}

          <input
            data-testid="baseinfo-title"
            ref={titleRef}
            type="text"
            className={`baseinfo-title-input ${editMode ? "editable" : ""}`}
            value={editMode ? editInfo.naziv : info.naziv}
            readOnly={!editMode}
            onChange={e => handleChange("naziv", e.target.value)}
            spellCheck={false}
          />

          <textarea
            data-testid="baseinfo-description"
            ref={textareaRef}
            className={`baseinfo-description-textarea ${editMode ? "editable" : ""}`}
            value={editMode ? editInfo.opis : info.opis}
            readOnly={!editMode}
            onChange={e => handleChange("opis", e.target.value)}
            rows={1}
            spellCheck={false}
          />

             <ImageFormatError
              message={showImageErrorModal ? imageError : ""}
              onClose={() => setShowImageError(false)}
            />

        </div>
      </div>
    </div>

 
  );
}

export default BaseInfo;
