// #1570: scrolls to the element a page's fragment names (the Help page's model-error sections), once the page has drawn it.
// Answers false when the page holds no such element.
window.consultologistScrollToId = (id) => {
	const element = document.getElementById(id);
	if (!element) {
		return false;
	}
	element.scrollIntoView();
	return true;
};
