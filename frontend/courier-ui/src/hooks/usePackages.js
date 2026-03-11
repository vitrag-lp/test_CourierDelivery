import { useState, useEffect, useCallback } from "react";
import { createPackage, fetchPackages, deletePackage } from "../api/packageApi";

export function usePackages() {
  const [packages, setPackages] = useState([]);
  const [loading, setLoading] = useState(false);
  const [fetchError, setFetchError] = useState(null);
  const [error, setError] = useState(null);

  const loadPackages = useCallback(async () => {
    setLoading(true);
    setFetchError(null);
    try {
      const data = await fetchPackages();
      console.log('data', data);
      setPackages(data);
    } catch (err) {
      setFetchError(err.message || "Could not load packages from server");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadPackages();
  }, [loadPackages]);

  const addPackage = async (formData) => {
    setLoading(true);
    setError(null);
    try {
      const newPkg = await createPackage(formData);
      setPackages((prev) => [...prev, newPkg]);
      return newPkg;
    } catch (err) {
      setError(err.message || "Failed to create package");
      throw err;
    } finally {
      setLoading(false);
    }
  };

  const removePackage = async (id) => {
    setError(null);
    try {
      await deletePackage(id);
      setPackages((prev) => prev.filter((p) => p.id !== id));
    } catch (err) {
      setError(err.message || "Failed to delete package");
      throw err;
    }
  };

  return {
    packages,
    loading,
    error,
    fetchError,
    addPackage,
    removePackage,
    reload: loadPackages,
  };
}
