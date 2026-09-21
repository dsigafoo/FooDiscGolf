window.FooDiscGolfSession = {
    checkSession: async function () {
        try {
            const response = await fetch("/account/session", {
                method: "POST",
                credentials: "same-origin",
                headers: {
                    "Content-Type": "application/json"
                }
            });

            if (response.status === 401) {
                return false;
            }

            return response.ok;
        }
        catch (error) {
            console.error("FooDiscGolf session check failed.", error);

            // Don't log the user out because of a temporary
            // network problem.
            return true;
        }
    }
};
