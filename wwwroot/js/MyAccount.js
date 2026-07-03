function toggleFavorite(tailorId, cardElement) {
    if (confirm("هل أنت متأكد من رغبتك في إزالة هذا الخياط من المفضلة؟")) {
        var tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
        var headers = {};
        if (tokenInput) {
            headers['RequestVerificationToken'] = tokenInput.value;
        }

        fetch('/Order/ToggleFavorite?tailorId=' + tailorId, {
            method: 'POST',
            headers: headers
        })
            .then(function (response) {
                return response.json();
            })
            .then(function (data) {
                if (data.success && !data.isFavorited) {
                    if (cardElement) {
                        cardElement.remove();

                        // If no favorites left, reload page to show empty message
                        var grid = document.querySelector('.tailors-grid');
                        if (grid && grid.children.length === 0) {
                            location.reload();
                        }
                    }
                }
            })
            .catch(function (error) {
                console.error('Error:', error);
            });
    }
}
