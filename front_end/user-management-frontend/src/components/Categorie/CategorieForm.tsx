import React, { useState } from "react";
import { CreateCategorieDto } from "../../types/categorie.types";
import { CategorieService } from "../../services/categorie.service";

export const CategorieForm: React.FC<{ onSuccess?: () => void }> = ({ onSuccess }) => {
  const [nom, setNom] = useState("");
  const [description, setDescription] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const dto: CreateCategorieDto = { nom, description };
      await CategorieService.create(dto);
      setNom("");
      setDescription("");
      if (onSuccess) onSuccess();
    } catch (error) {
      console.error("Erreur lors de la création :", error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      <div>
        <label>Nom :</label>
        <input value={nom} onChange={e => setNom(e.target.value)} required />
      </div>
      <div>
        <label>Description :</label>
        <input value={description} onChange={e => setDescription(e.target.value)} />
      </div>
      <button type="submit" disabled={loading}>
        {loading ? "Création..." : "Créer"}
      </button>
    </form>
  );
};
