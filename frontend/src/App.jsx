import { useEffect, useState } from 'react';
import {
  AppBar,
  Box,
  Button,
  Container,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Toolbar,
  Typography,
} from '@mui/material';
import AddIcon from '@mui/icons-material/Add';
import Login from './Login';
import RecipeDialog from './RecipeDialog';
import RecipeDetails from './RecipeDetails';
import { recipesApi } from './api';

export default function App() {
  const [username, setUsername] = useState(localStorage.getItem('username') || '');
  const [recipes, setRecipes] = useState([]);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [detailsOpen, setDetailsOpen] = useState(false);
  const [selected, setSelected] = useState(null);

  const loggedIn = Boolean(localStorage.getItem('token'));

  const load = async () => {
    setRecipes(await recipesApi.getAll());
  };

  useEffect(() => {
    if (loggedIn) load();
  }, [loggedIn]);

  const logout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('username');
    setUsername('');
  };

  const openNew = () => {
    setEditing(null);
    setDialogOpen(true);
  };

  const openDetails = (recipe) => {
    setSelected(recipe);
    setDetailsOpen(true);
  };

  const openEdit = (recipe) => {
    setDetailsOpen(false);
    setEditing(recipe);
    setDialogOpen(true);
  };

  const save = async (form) => {
    if (editing) {
      await recipesApi.update(editing.id, form);
      load();
    } else {
      await recipesApi.create(form);
    }
    setDialogOpen(false);
  };

  const remove = async (id) => {
    await recipesApi.remove(id);
    setDetailsOpen(false);
    load();
  };

  if (!loggedIn) {
    return <Login onLogin={setUsername} />;
  }

  return (
    <>
      <AppBar position="static">
        <Toolbar>
          <Typography variant="h6" sx={{ flexGrow: 1 }}>
            Recipe Book
          </Typography>
          <Typography variant="body2" sx={{ mr: 2 }}>
            {username}
          </Typography>
          <Button color="inherit" onClick={logout}>
            Logout
          </Button>
        </Toolbar>
      </AppBar>

      <Container sx={{ py: 4 }}>
        <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 3 }}>
          <Typography variant="h4">Recipes</Typography>
          <Button variant="contained" startIcon={<AddIcon />} onClick={openNew}>
            New Recipe
          </Button>
        </Box>

        <TableContainer component={Paper}>
          <Table>
            <TableHead>
              <TableRow>
                <TableCell>Title</TableCell>
                <TableCell>Description</TableCell>
                <TableCell>Created</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {recipes.map((recipe) => (
                <TableRow
                  key={recipe.id}
                  hover
                  onDoubleClick={() => openDetails(recipe)}
                  sx={{ cursor: 'pointer' }}
                >
                  <TableCell>{recipe.title}</TableCell>
                  <TableCell>{recipe.description}</TableCell>
                  <TableCell>{new Date(recipe.createdDate).toLocaleDateString()}</TableCell>
                </TableRow>
              ))}
              {recipes.length === 0 && (
                <TableRow>
                  <TableCell colSpan={3} align="center">
                    No recipes yet. Add one to get started.
                  </TableCell>
                </TableRow>
              )}
            </TableBody>
          </Table>
        </TableContainer>
        <Typography variant="caption" color="text.secondary" sx={{ mt: 1, display: 'block' }}>
          Double-click a row to view details.
        </Typography>
      </Container>

      <RecipeDetails
        open={detailsOpen}
        recipe={selected}
        onClose={() => setDetailsOpen(false)}
        onEdit={openEdit}
        onDelete={remove}
      />

      <RecipeDialog
        open={dialogOpen}
        recipe={editing}
        onClose={() => setDialogOpen(false)}
        onSave={save}
      />
    </>
  );
}
