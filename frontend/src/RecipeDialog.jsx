import { useEffect, useState } from 'react';
import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Stack,
  TextField,
} from '@mui/material';

const EMPTY = { title: '', description: '', ingredients: '', instructions: '' };

export default function RecipeDialog({ open, recipe, onClose, onSave }) {
  const [form, setForm] = useState(EMPTY);

  useEffect(() => {
    if (recipe) {
      setForm({
        title: recipe.title,
        description: recipe.description,
        ingredients: recipe.ingredients,
        instructions: recipe.instructions,
      });
    }
  }, [recipe]);

  const change = (field) => (e) => setForm({ ...form, [field]: e.target.value });

  return (
    <Dialog open={open} onClose={onClose} fullWidth maxWidth="sm">
      <DialogTitle>{recipe ? 'Edit Recipe' : 'New Recipe'}</DialogTitle>
      <DialogContent>
        <Stack spacing={2} sx={{ mt: 1 }}>
          <TextField label="Title" value={form.title} onChange={change('title')} fullWidth />
          <TextField
            label="Description"
            value={form.description}
            onChange={change('description')}
            fullWidth
          />
          <TextField
            label="Ingredients"
            value={form.ingredients}
            onChange={change('ingredients')}
            multiline
            minRows={2}
            fullWidth
          />
          <TextField
            label="Instructions"
            value={form.instructions}
            onChange={change('instructions')}
            multiline
            minRows={3}
            fullWidth
          />
        </Stack>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button
          variant="contained"
          onClick={() => onSave(form)}
          disabled={!form.title.trim()}
        >
          Save
        </Button>
      </DialogActions>
    </Dialog>
  );
}
