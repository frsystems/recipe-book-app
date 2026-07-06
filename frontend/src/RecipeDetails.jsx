import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Divider,
  Stack,
  Typography,
} from '@mui/material';

export default function RecipeDetails({ open, recipe, onClose, onEdit, onDelete }) {
  if (!recipe) return null;

  return (
    <Dialog open={open} onClose={onClose} fullWidth maxWidth="sm">
      <DialogTitle>{recipe.title}</DialogTitle>
      <DialogContent dividers>
        <Stack spacing={2}>
          <Typography variant="body1" color="text.secondary">
            {recipe.description}
          </Typography>
          <Divider />
          <div>
            <Typography variant="subtitle2">Ingredients</Typography>
            <Typography variant="body2" sx={{ whiteSpace: 'pre-wrap' }}>
              {recipe.ingredient}
            </Typography>
          </div>
          <div>
            <Typography variant="subtitle2">Instructions</Typography>
            <Typography variant="body2" sx={{ whiteSpace: 'pre-wrap' }}>
              {recipe.instructions}
            </Typography>
          </div>
          <Typography variant="caption" color="text.secondary">
            Created {new Date(recipe.createdAt).toLocaleString()}
          </Typography>
        </Stack>
      </DialogContent>
      <DialogActions>
        <Button color="error" onClick={() => onDelete(recipe.id)}>
          Delete
        </Button>
        <Button onClick={() => onEdit(recipe)}>Edit</Button>
        <Button variant="contained" onClick={onClose}>
          Close
        </Button>
      </DialogActions>
    </Dialog>
  );
}
