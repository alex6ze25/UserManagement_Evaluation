import React, { useEffect, useState } from "react";
import { CategorieDto } from "../../types/categorie.types";
import { CategorieService } from "../../services/categorie.service";

export const CategorieList: React.FC = () => {
    const [categories, setCategories] = useState<CategorieDto[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        fetchCategories();
    }, []);

    const fetchCategories = async () => {
        try {
            const data = await CategorieService.getAll();
            setCategories(data);
        } catch (error) {
            console.error("Erreur lors du chargement des catégories:", error);
        } finally {
            setLoading(false);
        }
    };

    const handleDelete = async (id: number) => {
        if (!confirm("Voulez-vous vraiment supprimer cette catégorie ?")) return;
        try {
            await CategorieService.delete(id);
            setCategories(categories.filter(c => c.id !== id));
        } catch (error) {
            console.error("Erreur lors de la suppression :", error);
        }
    };

    if (loading) return <p>Chargement...</p>;

    return (
        <div>
            <h2>Liste des Catégories</h2>
            <table>
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Nom</th>
                        <th>Description</th>
                    </tr>
                </thead>
                <tbody>
                    {categories.map(c => (
                        <tr key={c.id}>
                            <td>{c.id}</td>
                            <td>{c.nom}</td>
                            <td>{c.description}</td>
                            <td>
                                <button onClick={() => handleDelete(c.id)}>Supprimer</button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};
